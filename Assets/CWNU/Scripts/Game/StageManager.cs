using UnityEngine;

/// <summary>
/// 각 씬(스테이지)에 하나씩 배치.
/// - 씬 진입 시 목표금액(goalMoney) 표시 갱신
/// - Maze2에서 할당량 달성 시 GameManager.TriggerQuotaGameOver() 호출
/// - 씬 전환 트리거 메서드 제공 (DoorInteraction이나 버튼에서 호출 가능)
/// </summary>
public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }

    [Header("이 씬의 종류")]
    public StageType stageType = StageType.MainStage;

    [Header("Maze2 할당량 체크 (Maze2 씬에서만 사용)")]
    [Tooltip("true이면 매 Update마다 돈 체크 → 목표 도달 시 GameOver")]
    public bool checkQuotaInThisScene = false;

    private bool _gameOverTriggered = false;

    public enum StageType { MainMenu, MainStage, Maze1, Maze2, SpecialRoom }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        // Maze2 씬은 할당량 체크 자동 활성화
        if (stageType == StageType.Maze2)
            checkQuotaInThisScene = true;
    }

    void Update()
    {
        if (!checkQuotaInThisScene || _gameOverTriggered) return;

        if (PlayerStats.Instance == null || GameManager.Instance == null) return;

        if (PlayerStats.Instance.currentMoney >= GameManager.Instance.GetStage2Quota())
        {
            _gameOverTriggered = true;
            GameManager.Instance.TriggerQuotaGameOver();
        }
    }

    // ── 씬 전환 메서드 (도어 오브젝트나 UI 버튼에 연결) ──────────────────

    public void LoadMaze1()         => GameManager.Instance?.GoToMaze1();
    public void LoadMainStage()     => GameManager.Instance?.ReturnToMainStage();
    public void LoadMaze2()         => GameManager.Instance?.GoToMaze2();
    public void LoadSpecialRoom()   => GameManager.Instance?.GoToSpecialRoom();
    public void LoadMainMenu()      => GameManager.Instance?.ReturnToMainMenu();
}
