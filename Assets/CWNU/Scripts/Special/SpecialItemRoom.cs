using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// SpecialItemRoom 씬 전용 매니저. (최우선 과제)
///
/// 역할:
///   1. 씬 시작 시 특별 아이템 스폰 포인트에 아이템 생성
///   2. 제한 시간 표시 (선택)
///   3. 남은 아이템 수 표시
///   4. 시간 초과 또는 아이템 소진 시 MainStage로 복귀
///
/// ── 씬 세팅 ─────────────────────────────────────────────────────────
/// 1. 빈 씬 생성 → "SpecialItemRoom" 으로 저장
/// 2. 이 스크립트를 빈 GameObject("SpecialRoomManager")에 Add
/// 3. spawnPoints 배열에 아이템이 생성될 Empty 트랜스폼 연결
/// 4. specialItemPrefabs에 아이템 Prefab 연결 (ItemPickup 컴포넌트 필수)
/// 5. Build Settings에 씬 추가
/// ─────────────────────────────────────────────────────────────────────
/// </summary>
public class SpecialItemRoom : MonoBehaviour
{
    public static SpecialItemRoom Instance { get; private set; }

    [Header("스폰 설정")]
    [Tooltip("아이템이 생성될 위치 Empty 트랜스폼들")]
    public Transform[] spawnPoints;

    [Tooltip("스폰할 특별 아이템 프리팹 (ItemPickup 컴포넌트 필수)")]
    public GameObject[] specialItemPrefabs;

    [Tooltip("각 스폰 포인트에 랜덤 아이템 배치 여부 (false = 순서대로)")]
    public bool randomizeItems = true;

    [Header("타이머")]
    public bool useTimer = true;
    public float roomTimer = 60f;   // 초
    private float _remainingTime;

    [Header("UI")]
    public TextMeshProUGUI timerText;       // "남은 시간: 00:45"
    public TextMeshProUGUI itemCountText;   // "아이템: 2 / 5"
    public TextMeshProUGUI titleText;

    [Header("복귀 딜레이")]
    public float returnDelay = 2f;

    // ─────────────────────────────────────────────────────────────────────
    private List<GameObject> _spawnedItems = new();
    private int _totalItems  = 0;
    private int _pickedItems = 0;
    private bool _isExiting  = false;

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        _remainingTime = roomTimer;

        if (titleText != null) titleText.text = "특별 아이템 룸";

        SpawnItems();
        UpdateUI();

        // 커서 잠금
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;

        SoundManager.Instance?.PlayBGM(SoundManager.BGMType.Stage);
    }

    void Update()
    {
        if (_isExiting) return;

        if (useTimer)
        {
            _remainingTime -= Time.deltaTime;
            UpdateTimerUI();

            if (_remainingTime <= 0f)
            {
                _remainingTime = 0f;
                StartCoroutine(ExitRoom("시간 초과!"));
            }
        }

        // 아이템이 모두 사라졌는지 체크
        CheckAllItemsGone();
    }

    // ─────────────────────────────────────────────────────────────────────
    void SpawnItems()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;
        if (specialItemPrefabs == null || specialItemPrefabs.Length == 0) return;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i] == null) continue;

            int prefabIdx = randomizeItems
                ? Random.Range(0, specialItemPrefabs.Length)
                : i % specialItemPrefabs.Length;

            GameObject prefab = specialItemPrefabs[prefabIdx];
            if (prefab == null) continue;

            GameObject obj = Instantiate(prefab, spawnPoints[i].position, spawnPoints[i].rotation);
            _spawnedItems.Add(obj);
        }

        _totalItems  = _spawnedItems.Count;
        _pickedItems = 0;
    }

    void CheckAllItemsGone()
    {
        int activeCount = 0;
        foreach (var item in _spawnedItems)
            if (item != null && item.activeInHierarchy) activeCount++;

        int newPickedCount = _totalItems - activeCount;
        if (newPickedCount != _pickedItems)
        {
            _pickedItems = newPickedCount;
            UpdateItemCountUI();

            if (_pickedItems > 0)
                SoundManager.Instance?.PlaySFX(SoundManager.SFXType.SpecialItem);

            // 아이템 전부 수거 시 자동 복귀
            if (_pickedItems >= _totalItems && _totalItems > 0)
                StartCoroutine(ExitRoom("아이템 전부 획득!"));
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    IEnumerator ExitRoom(string reason)
    {
        if (_isExiting) yield break;
        _isExiting = true;

        Debug.Log($"[SpecialRoom] 룸 종료: {reason}");
        if (titleText != null) titleText.text = reason;

        yield return new WaitForSeconds(returnDelay);

        GameManager.Instance?.ReturnToMainStage();
    }

    // ── UI ────────────────────────────────────────────────────────────────
    void UpdateUI()
    {
        UpdateTimerUI();
        UpdateItemCountUI();
    }

    void UpdateTimerUI()
    {
        if (timerText == null || !useTimer) return;
        int sec = Mathf.CeilToInt(_remainingTime);
        timerText.text = $"남은 시간: {sec / 60:00}:{sec % 60:00}";
        timerText.color = _remainingTime <= 10f ? Color.red : Color.white;
    }

    void UpdateItemCountUI()
    {
        if (itemCountText == null) return;
        itemCountText.text = $"아이템: {_pickedItems} / {_totalItems}";
    }

    // ─────────────────────────────────────────────────────────────────────
    /// <summary>외부에서 "나가기" 트리거 연결용</summary>
    public void ForceExit() => StartCoroutine(ExitRoom("퇴장"));
}
