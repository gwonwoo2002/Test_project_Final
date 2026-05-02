using System.Collections;
using UnityEngine;

// MonsterRespawnManager 오브젝트에 부착.
// 맵 최대 몬스터 1마리 유지.
// 스폰 트리거: SpawnPointTrigger.cs (각 스폰 포인트에 부착)
// 끝방 리스폰: EndRoomTrigger.cs → TriggerRespawn() 호출
//
// ※ Destroy + Instantiate 방식 사용 금지.
//   리스폰은 MonsterAI.OnKilled()에 위임해 MissingReferenceException 방지.
public class MonsterRespawn : MonoBehaviour
{
    public static MonsterRespawn Instance { get; private set; }

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;   // Inspector에서 스폰 포인트 연결
    public GameObject monsterPrefab;  // 몬스터 프리팹 연결 (최초 1회 생성에만 사용)
    public int maxMonsters = 1;

    private MonsterAI currentMonsterAI;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        MonsterAI existing = FindObjectOfType<MonsterAI>(true);
        if (existing != null)
            currentMonsterAI = existing;
    }

    // SpawnPointTrigger에서 호출 — 몬스터가 없을 때만 랜덤 스폰 포인트에서 생성
    public void SpawnAtRandom()
    {
        if (monsterPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("[MonsterRespawn] monsterPrefab 또는 spawnPoints 미설정!");
            return;
        }

        int activeCount = FindObjectsByType<MonsterAI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
        if (activeCount >= maxMonsters)
        {
            Debug.Log($"[MonsterRespawn] 몬스터 {activeCount}/{maxMonsters} 최대치. 스폰 취소.");
            return;
        }

        int idx = Random.Range(0, spawnPoints.Length);
        GameObject obj = Instantiate(monsterPrefab, spawnPoints[idx].position, spawnPoints[idx].rotation);
        currentMonsterAI = obj.GetComponent<MonsterAI>();
        if (currentMonsterAI != null)
            currentMonsterAI.skipRespawnDelay = true;
        Debug.Log($"[MonsterRespawn] Monster spawned at spawnPoint[{idx}]");
    }

    // EndRoomTrigger에서 호출 — 몬스터를 Destroy하지 않고 OnKilled()로 내부 리스폰 위임
    // 딜레이는 MonsterAI.respawnDelay를 그대로 사용
    public void TriggerRespawn()
    {
        if (currentMonsterAI == null)
        {
            Debug.LogWarning("[MonsterRespawn] currentMonsterAI 없음 — 즉시 스폰 시도");
            SpawnAtRandom();
            return;
        }

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("[MonsterRespawn] spawnPoints 미설정!");
            return;
        }

        int idx = Random.Range(0, spawnPoints.Length);
        currentMonsterAI.respawnPoint = spawnPoints[idx];
        currentMonsterAI.OnKilled();
        Debug.Log($"[MonsterRespawn] 리스폰 예약 → spawnPoint[{idx}] ({currentMonsterAI.respawnDelay}초 후)");
    }

    // MonsterAI.EnterRespawning()에서 호출 — 비활성 오브젝트 대신 타이머 실행
    public void ScheduleRespawn(MonsterAI target, float delay)
    {
        StartCoroutine(RespawnAfterDelay(target, delay));
    }

    IEnumerator RespawnAfterDelay(MonsterAI target, float delay)
    {
        Debug.Log($"[Monster] 리스폰 대기 ({delay}초)...");
        yield return new WaitForSeconds(delay);
        target?.Respawn();
    }

#if UNITY_EDITOR
    [ContextMenu("EndRoomTrigger 즉시 리스폰 테스트")]
    void EditorTriggerRespawn()
    {
        if (!Application.isPlaying) return;
        if (currentMonsterAI == null || spawnPoints == null || spawnPoints.Length == 0) return;

        int idx = Random.Range(0, spawnPoints.Length);
        currentMonsterAI.respawnPoint = spawnPoints[idx];

        float saved = currentMonsterAI.respawnDelay;
        currentMonsterAI.respawnDelay = 0f;
        currentMonsterAI.OnKilled();
        currentMonsterAI.respawnDelay = saved;

        Debug.Log("[MonsterRespawn] EndRoomTrigger 즉시 리스폰 테스트 실행");
    }
#endif
}
