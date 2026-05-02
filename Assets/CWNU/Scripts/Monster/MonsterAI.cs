/*
 * ============================================================
 * MonsterAI.cs — 몬스터 AI 상태 머신
 * ============================================================
 * 전체 상태 흐름도:
 *
 *   [Respawning] ──(리젠 완료)──────────────────→ [Patrol]
 *                                                      │
 *                                           CanSeePlayer() == true
 *                                                      │
 *                                                      ↓
 *                      ┌──────────────────────────  [Stare]
 *                      │  (Attack 종료 후 복귀)         │
 *                      │                        stareDuration 완료
 *                      │                               │
 *                      │                               ↓
 *                   [Attack] ←──(플레이어 접촉)──── [Chase]
 *                                                      │
 *                                             chaseDuration 만료
 *                                                      │
 *                                                      ↓
 *                                                 [Standby]
 *                                              ↙           ↘
 *                               CanSeePlayer()==true    시야 밖 + 시간 만료
 *                                      ↓                      ↓
 *                               Chase 재개              Patrol 복귀
 *
 * 걷기 → 뛰기 전환:
 *   aliveTimer > walkDuration 이면 영구적으로 isRunning = true
 *   isRunning 리셋은 오직 RespawnRoutine() 내부에서만 수행
 *
 * aliveTimer 증가 예외:
 *   Respawning, Attack 상태에서는 aliveTimer 증가하지 않음
 * ============================================================
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MonsterAI : MonoBehaviour
{
    // ─── 상태 열거형 ────────────────────────────────────────────
    public enum State { Respawning, Patrol, Stare, Chase, Standby, Attack }

    // ─── 리젠 설정 ──────────────────────────────────────────────
    [Header("=== 리젠 설정 ===")]
    [Tooltip("처치 후 리젠까지 대기 시간 (초)")]
    public float respawnDelay = 10f;
    [Tooltip("리젠될 위치 Transform")]
    public Transform respawnPoint;

    // ─── 이동 속도 ──────────────────────────────────────────────
    [Header("=== 이동 속도 ===")]
    [Tooltip("걷기 이동 속도")]
    public float walkSpeed = 2f;
    [Tooltip("달리기 이동 속도")]
    public float runSpeed = 5f;
    [Tooltip("리젠 후 걷는 시간 (초). 이 시간 이후 영구적으로 달리기 전환")]
    public float walkDuration = 20f;

    // ─── 순찰 설정 ──────────────────────────────────────────────
    [Header("=== 순찰 설정 ===")]
    [Tooltip("순찰할 방 목록 (방별 웨이포인트 배열)")]
    public List<RoomWaypoints> rooms = new List<RoomWaypoints>();
    [Tooltip("웨이포인트 도착 판정 거리")]
    public float waypointReachDistance = 0.8f;

    // ─── 감지 설정 ──────────────────────────────────────────────
    [Header("=== 감지 설정 ===")]
    [Tooltip("시야각 (도, 좌우 합산)")]
    public float viewAngle = 90f;
    [Tooltip("최대 시야 거리")]
    public float viewRange = 12f;
    [Tooltip("몬스터 눈 높이 (시야 레이캐스트 시작점)")]
    public float eyeHeight = 1.6f;
    [Tooltip("시야를 차단하는 레이어 (벽, 장애물 등)")]
    public LayerMask obstacleMask;
    [Tooltip("플레이어 레이어")]
    public LayerMask playerMask;

    // ─── 행동 타이밍 ────────────────────────────────────────────
    [Header("=== 행동 타이밍 ===")]
    [Tooltip("플레이어 발견 후 응시 시간 (초)")]
    public float stareDuration = 2.5f;
    [Tooltip("응시 중 플레이어 방향으로 회전하는 속도")]
    public float stareRotateSpeed = 3f;
    [Tooltip("추적 제한 시간 (초). 이 시간 동안 못 잡으면 Standby 진입")]
    public float chaseDuration = 15f;
    [Tooltip("Chase 중 플레이어 시야 이탈 후 포기까지 대기 시간 (초)")]
    public float losePlayerTime = 3f;
    [Tooltip("Standby 상태에서 시야 재확인 대기 시간 (초)")]
    public float standbyDuration = 4f;

    // ─── 애니메이션 ─────────────────────────────────────────────
    [Header("=== 애니메이션 ===")]
    [Tooltip("몬스터 Animator 컴포넌트")]
    public Animator animator;
    [Tooltip("공격 애니메이션 Trigger 파라미터 이름")]
    public string attackTriggerName = "Attack";
    [Tooltip("걷기 애니메이션 Bool 파라미터 이름")]
    public string walkBoolName = "IsWalking";
    [Tooltip("달리기 애니메이션 Bool 파라미터 이름")]
    public string runBoolName = "IsRunning";
    [Tooltip("응시 애니메이션 Bool 파라미터 이름")]
    public string stareBoolName = "IsStaring";

    // ─── 프로퍼티 ───────────────────────────────────────────────
    public State CurrentState => currentState;

    // ─── 내부 변수 ──────────────────────────────────────────────
    private State currentState;
    private NavMeshAgent agent;
    private Transform player;

    private float stateTimer;        // 현재 상태 경과 시간
    private float aliveTimer;        // 리젠 후 생존 시간 (Respawning·Attack 상태에서는 증가 안 함)
    private bool  isRunning;         // 걷기/뛰기 전환 플래그 (RespawnRoutine에서만 false로 초기화)
    private float loseSightTimer;    // Chase 중 시야 이탈 누적 시간

    // 순찰 인덱스
    private int currentRoomIndex = 0;
    private int currentWaypointIndex = 0;

    // ─── 초기화 ─────────────────────────────────────────────────
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
            Debug.LogError("[MonsterAI] NavMeshAgent 컴포넌트가 없습니다. 몬스터 오브젝트에 추가해주세요.", this);
    }

    // MonsterRespawn에 의해 프리팹으로 생성된 경우 딜레이 없이 즉시 순찰 시작
    public bool skipRespawnDelay = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogWarning("[MonsterAI] 'Player' 태그를 가진 오브젝트를 찾을 수 없습니다.");

        if (skipRespawnDelay)
        {
            aliveTimer = 0f;
            isRunning = false;
            agent.speed = walkSpeed;
            EnterPatrol();
        }
        else
        {
            EnterRespawning();
        }
    }

    void Update()
    {
        // Respawning, Attack 상태에서는 aliveTimer 증가하지 않음
        if (currentState != State.Respawning && currentState != State.Attack)
        {
            aliveTimer += Time.deltaTime;

            // walkDuration 초과 시 영구적으로 뛰기 전환
            if (!isRunning && aliveTimer > walkDuration)
            {
                isRunning = true;
                // Patrol 중이라면 즉시 속도 반영
                if (currentState == State.Patrol)
                    agent.speed = runSpeed;
            }
        }

        switch (currentState)
        {
            case State.Respawning: /* 코루틴으로 처리 */         break;
            case State.Patrol:     UpdatePatrol();               break;
            case State.Stare:      UpdateStare();                break;
            case State.Chase:      UpdateChase();                break;
            case State.Standby:    UpdateStandby();              break;
            case State.Attack:     UpdateAttack();               break;
        }
    }

    // ============================================================
    // [Respawning] 리젠 상태
    // 게임 시작 또는 OnKilled() 호출 시 진입.
    // respawnDelay 초 대기 후 respawnPoint 위치로 이동해 리젠.
    // aliveTimer = 0, isRunning = false 초기화 후 Patrol 진입.
    // ============================================================
    void EnterRespawning()
    {
        currentState = State.Respawning;

        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }
        if (agent != null)
            agent.enabled = false;

        StopAllCoroutines();

        // gameObject.SetActive(false) 시 이 오브젝트의 코루틴이 모두 중단되므로
        // 타이머는 항상 활성 상태인 MonsterRespawn에 위임
        gameObject.SetActive(false);

        if (MonsterRespawn.Instance != null)
            MonsterRespawn.Instance.ScheduleRespawn(this, respawnDelay);
        else
            Debug.LogError("[Monster] MonsterRespawn.Instance 없음 — 리스폰 불가");
    }

    // MonsterRespawn.ScheduleRespawn()이 딜레이 후 호출
    public void Respawn()
    {
        if (respawnPoint != null)
            transform.position = respawnPoint.position;
        else
            Debug.LogError("[Monster] SpawnPoint 없음");

        gameObject.SetActive(true);
        StartCoroutine(FinishRespawn());
    }

    IEnumerator FinishRespawn()
    {
        yield return null; // 한 프레임 대기 (NavMesh 등록 완료)

        if (agent != null)
        {
            agent.enabled = true;
            agent.isStopped = false;
        }

        aliveTimer = 0f;
        isRunning = false;
        currentRoomIndex = 0;
        currentWaypointIndex = 0;
        if (agent != null) agent.speed = walkSpeed;

        Debug.Log("[Monster] 리스폰 완료 → " + transform.position);
        EnterPatrol();
    }

#if UNITY_EDITOR
    [ContextMenu("즉시 리스폰 테스트")]
    void EditorForceRespawn()
    {
        if (!Application.isPlaying) return;
        float saved = respawnDelay;
        respawnDelay = 0f;
        EnterRespawning();
        respawnDelay = saved;
        Debug.Log("[MonsterAI] 즉시 리스폰 테스트 실행");
    }
#endif

    // ============================================================
    // [Patrol] 순찰 상태
    // rooms 배열 기반으로 방을 순서대로 순찰.
    // 현재 방의 웨이포인트를 순서대로 모두 방문 → 다음 방으로 전진.
    // 한 방에서 무한 루프하지 않음.
    // CanSeePlayer() == true 이면 Stare 진입.
    // ============================================================
    void EnterPatrol()
    {
        currentState = State.Patrol;
        agent.isStopped = false;
        agent.updateRotation = false;

        agent.speed = isRunning ? runSpeed : walkSpeed;
        SetAnimMove(!isRunning, isRunning);
        SetAnimBool(stareBoolName, false);

        MoveToCurrentWaypoint();
    }

    void UpdatePatrol()
    {
        if (CanSeePlayer())
        {
            EnterChase();
            return;
        }

        RotateTowardVelocity();

        if (!agent.pathPending && agent.remainingDistance < waypointReachDistance)
            AdvanceWaypoint();
    }

    // 다음 웨이포인트로 인덱스 전진
    void AdvanceWaypoint()
    {
        if (rooms == null || rooms.Count == 0) return;

        RoomWaypoints currentRoom = rooms[currentRoomIndex];
        if (currentRoom == null || currentRoom.waypoints == null || currentRoom.waypoints.Count == 0)
        {
            AdvanceRoom();
            return;
        }

        currentWaypointIndex++;

        // 현재 방의 모든 웨이포인트 방문 완료 → 다음 방으로
        if (currentWaypointIndex >= currentRoom.waypoints.Count)
        {
            currentWaypointIndex = 0;
            AdvanceRoom();
        }
        else
        {
            MoveToCurrentWaypoint();
        }
    }

    // 다음 방으로 순환 이동
    void AdvanceRoom()
    {
        if (rooms == null || rooms.Count == 0) return;
        currentRoomIndex = (currentRoomIndex + 1) % rooms.Count;
        currentWaypointIndex = 0;
        MoveToCurrentWaypoint();
    }

    // 현재 인덱스의 웨이포인트로 이동 명령
    void MoveToCurrentWaypoint()
    {
        if (rooms == null || rooms.Count == 0) return;
        if (currentRoomIndex >= rooms.Count) return;

        RoomWaypoints room = rooms[currentRoomIndex];
        if (room == null || room.waypoints == null || room.waypoints.Count == 0) return;
        if (currentWaypointIndex >= room.waypoints.Count) return;

        Transform wp = room.waypoints[currentWaypointIndex];
        if (wp != null)
            agent.SetDestination(wp.position);
    }

    // ============================================================
    // [Stare] 응시 상태
    // 제자리에서 플레이어 방향으로 Slerp 회전하며 stareDuration 초 대기.
    // 시간 완료 후 Chase 진입.
    // Attack 종료 후 OnAttackAnimationEnd()를 통해 이 상태로 복귀.
    // ============================================================
    void EnterStare()
    {
        currentState = State.Stare;
        stateTimer = 0f;

        agent.ResetPath();
        agent.isStopped = true;

        SetAnimMove(false, false);
        SetAnimBool(stareBoolName, true);
    }

    void UpdateStare()
    {
        stateTimer += Time.deltaTime;

        // 플레이어 방향으로 천천히 회전
        if (player != null)
        {
            Vector3 dir = player.position - transform.position;
            dir.y = 0f;
            if (dir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, targetRot, stareRotateSpeed * Time.deltaTime);
            }
        }

        // 응시 시간 완료 → Chase 진입
        if (stateTimer >= stareDuration)
            EnterChase();
    }

    // ============================================================
    // [Chase] 추적 상태
    // 항상 runSpeed로 이동. 매 프레임 플레이어 위치 추적.
    // chaseDuration 만료 시 Standby 진입.
    // ============================================================
    void EnterChase()
    {
        currentState  = State.Chase;
        stateTimer    = 0f;
        loseSightTimer = 0f;

        agent.isStopped = false;
        agent.updateRotation = false;
        agent.speed = runSpeed;

        SetAnimMove(false, true);
        SetAnimBool(stareBoolName, false);
    }

    void UpdateChase()
    {
        stateTimer += Time.deltaTime;

        if (CanSeePlayer())
        {
            loseSightTimer = 0f;
            if (player != null && agent.isOnNavMesh)
            {
                Vector3 dest = player.position;
                dest.y = transform.position.y;
                agent.SetDestination(dest);
            }
        }
        else
        {
            loseSightTimer += Time.deltaTime;
            if (loseSightTimer >= losePlayerTime)
            {
                EnterPatrol();
                return;
            }
        }

        RotateTowardVelocity();

        if (stateTimer >= chaseDuration)
            EnterStandby();
    }

    // ============================================================
    // [Standby] 대기 상태
    // 제자리에 멈추고 standbyDuration 동안 매 프레임 시야 재확인.
    //   - 시야 안 → Chase 재개
    //   - 시야 밖 + 시간 만료 → Patrol 복귀 (isRunning 그대로 유지)
    // ============================================================
    void EnterStandby()
    {
        currentState = State.Standby;
        stateTimer = 0f;

        agent.ResetPath();
        agent.isStopped = true;

        SetAnimMove(false, false);
        SetAnimBool(stareBoolName, false);
    }

    void UpdateStandby()
    {
        stateTimer += Time.deltaTime;

        // 시야 안이면 즉시 Chase 재개
        if (CanSeePlayer())
        {
            EnterChase();
            return;
        }

        // 시야 밖 + 시간 만료 → Patrol 복귀 (isRunning 유지)
        if (stateTimer >= standbyDuration)
            EnterPatrol();
    }

    // ============================================================
    // [Attack] 공격 상태
    // Chase 중 OnTriggerEnter에서 플레이어 접촉 시 진입.
    // 중복 진입 방지: 이미 Attack 상태이면 무시.
    // 공격 애니메이션 재생 후 AnimationEvent가 OnAttackAnimationEnd() 호출.
    // OnAttackAnimationEnd() → EnterStare() → EnterChase() 흐름.
    // ============================================================
    void EnterAttack()
    {
        agent.ResetPath();
        agent.isStopped = true;
        currentState = State.Attack;
        stateTimer = 0f;

        SetAnimMove(false, false);
        SetAnimBool(stareBoolName, false);
        TriggerAnim(attackTriggerName);
    }


    // AnimationEvent 미설정 대비 타임아웃 (3초 후 자동으로 Stare 복귀)
    void UpdateAttack()
    {
        stateTimer += Time.deltaTime;
        if (stateTimer >= 3f)
            EnterStare();
    }

    void OnTriggerEnter(Collider other)
    {
        // Attack 상태 중복 진입 방지, Chase 상태일 때만 공격 진입
        if (currentState == State.Attack) return;
        if (currentState == State.Chase && other.CompareTag("Player"))
            EnterAttack();
    }

    // ============================================================
    // 외부 호출 공개 메서드
    // ============================================================

    // 몬스터 처치 시 외부(MonsterRespawn 등)에서 호출 → Respawning 재시작
    public void OnKilled()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        StopAllCoroutines();
        EnterRespawning();
    }

    // 공격 애니메이션 클립 마지막 프레임 AnimationEvent에서 호출
    // Inspector의 Animation 탭에서 공격 클립 마지막 프레임에 이 메서드를 등록할 것
    public void OnAttackAnimationEnd()
    {
        EnterStare();
    }

    // ============================================================
    // CanSeePlayer() — 시야 감지 로직 (5단계 체크)
    // 1. player == null → false
    // 2. 눈 위치에서 플레이어까지 거리 > viewRange → false
    // 3. 시야각 초과 → false
    // 4. 장애물 레이캐스트에 막히면 → false
    // 5. 모두 통과 → true
    // ============================================================
    bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eyePos  = transform.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = player.position - eyePos;
        float dist = toPlayer.magnitude;

        // 거리 체크
        if (dist > viewRange) return false;

        // 시야각 체크 (수평 방향만)
        Vector3 toPlayerFlat = new Vector3(toPlayer.x, 0f, toPlayer.z);
        if (Vector3.Angle(transform.forward, toPlayerFlat) > viewAngle * 0.5f) return false;

        // 장애물 레이캐스트 체크
        if (Physics.Raycast(eyePos, toPlayer.normalized, dist, obstacleMask)) return false;

        return true;
    }

    // ============================================================
    // 애니메이션 헬퍼 메서드
    // animator가 null이거나 파라미터 이름이 비어있으면 에러 없이 무시
    // ============================================================

    // NavMeshAgent velocity 기반 수평 회전 (Y축만, 수직 기울임 방지)
    void RotateTowardVelocity()
    {
        Vector3 vel = agent.velocity;
        vel.y = 0f;
        if (vel.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(vel);
    }

    // IsWalking, IsRunning Bool을 동시에 설정
    void SetAnimMove(bool walking, bool running)
    {
        if (animator == null) return;
        if (!string.IsNullOrEmpty(walkBoolName)) animator.SetBool(walkBoolName, walking);
        if (!string.IsNullOrEmpty(runBoolName))  animator.SetBool(runBoolName,  running);
    }

    // 단일 Bool 파라미터 설정
    void SetAnimBool(string param, bool value)
    {
        if (animator == null || string.IsNullOrEmpty(param)) return;
        animator.SetBool(param, value);
    }

    // Trigger 파라미터 발동
    void TriggerAnim(string param)
    {
        if (animator == null || string.IsNullOrEmpty(param)) return;
        animator.SetTrigger(param);
    }

    // ============================================================
    // 에디터 기즈모 — 씬 뷰 시각화
    // ============================================================
#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;

        // 시야 범위: 노란색 WireSphere + 시야각 경계선
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyePos, viewRange);

        float halfAngle = viewAngle * 0.5f;
        Vector3 leftDir  = Quaternion.Euler(0, -halfAngle, 0) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0,  halfAngle, 0) * transform.forward;
        Gizmos.DrawRay(eyePos, leftDir  * viewRange);
        Gizmos.DrawRay(eyePos, rightDir * viewRange);

        // 현재 목표 웨이포인트: 초록색 선
        if (rooms != null && rooms.Count > 0
            && currentRoomIndex < rooms.Count
            && rooms[currentRoomIndex] != null
            && rooms[currentRoomIndex].waypoints != null
            && currentWaypointIndex < rooms[currentRoomIndex].waypoints.Count)
        {
            Transform wp = rooms[currentRoomIndex].waypoints[currentWaypointIndex];
            if (wp != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, wp.position);
                Gizmos.DrawSphere(wp.position, 0.2f);
            }
        }
    }
#endif
}

// ============================================================
// RoomWaypoints — 방별 웨이포인트 데이터 클래스
// Inspector에서 방 이름과 웨이포인트 목록을 직접 설정
// ============================================================
[System.Serializable]
public class RoomWaypoints
{
    [Tooltip("방 이름 (에디터 식별용)")]
    public string roomName;
    [Tooltip("이 방의 웨이포인트 Transform 목록")]
    public List<Transform> waypoints = new List<Transform>();
}
