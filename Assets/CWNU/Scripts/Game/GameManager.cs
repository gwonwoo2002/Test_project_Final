using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 게임 전체 상태를 관리하는 싱글톤. DontDestroyOnLoad.
/// 씬 이름은 Inspector에서 설정.
///
/// 흐름: MainMenu → MainStage ↔ Maze1 → MainStage ↔ Maze2 → GameOver
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { MainMenu, MainStage, Maze1, Maze2, GameOver }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    [Header("씬 이름 (Build Settings와 일치시키세요)")]
    public string mainMenuScene    = "GameStartScene";
    public string mainStageScene   = "SampleScene";
    public string maze1Scene       = "Maze1";
    public string maze2Scene       = "Maze2";
    public string specialItemScene = "SpecialItemRoom";

    [Header("할당량 설정")]
    public float stage1Quota = 500f;   // Maze1 완료 후 MainStage에서 달성 권장 금액
    public float stage2Quota = 1000f;  // Maze2까지 총 달성 목표 금액 (게임오버 조건)

    // 게임 종료 원인
    public enum EndReason { QuotaFilled, PlayerDead }
    public EndReason LastEndReason { get; private set; }

    // 씬 전환 중 플레이어가 가져가야 할 돈(씬 간 유지)
    private float _savedMoney = 0f;
    public float SavedMoney => _savedMoney;

    // 이벤트
    public static event System.Action<GameState>  OnStateChanged;
    public static event System.Action<EndReason>  OnGameOver;

    // ─────────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // 씬 로드 완료 후 PlayerStats에 저장된 돈 복원
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (PlayerStats.Instance != null && CurrentState != GameState.MainMenu)
        {
            PlayerStats.Instance.currentMoney = _savedMoney;

            // 현재 스테이지 목표금액 설정
            if (CurrentState == GameState.Maze2 || CurrentState == GameState.MainStage)
                PlayerStats.Instance.goalMoney = stage2Quota;
            else
                PlayerStats.Instance.goalMoney = stage1Quota;

            // 플레이어 사망 이벤트 연결
            PlayerStats.Instance.onPlayerDeath.RemoveListener(OnPlayerDied);
            PlayerStats.Instance.onPlayerDeath.AddListener(OnPlayerDied);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 공개 흐름 메서드 (StageManager / UI 버튼에서 호출)

    public void StartNewGame()
    {
        _savedMoney = 0f;
        SetState(GameState.MainStage);
        SceneManager.LoadScene(mainStageScene);
        SoundManager.Instance?.PlayBGM(SoundManager.BGMType.Stage);
    }

    public void GoToMaze1()
    {
        SaveCurrentMoney();
        SetState(GameState.Maze1);
        SceneManager.LoadScene(maze1Scene);
    }

    public void ReturnToMainStage()
    {
        SaveCurrentMoney();
        SetState(GameState.MainStage);
        SceneManager.LoadScene(mainStageScene);
    }

    public void GoToMaze2()
    {
        SaveCurrentMoney();
        SetState(GameState.Maze2);
        SceneManager.LoadScene(maze2Scene);
    }

    public void GoToSpecialRoom()
    {
        SaveCurrentMoney();
        SetState(GameState.MainStage); // 특별룸은 MainStage 상태 유지
        SceneManager.LoadScene(specialItemScene);
    }

    public void ReturnToMainMenu()
    {
        _savedMoney = 0f;
        SetState(GameState.MainMenu);
        SceneManager.LoadScene(mainMenuScene);
        SoundManager.Instance?.PlayBGM(SoundManager.BGMType.Menu);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // 게임오버 트리거

    /// <summary>Maze2에서 할당량 달성 시 StageManager가 호출</summary>
    public void TriggerQuotaGameOver()
    {
        LastEndReason = EndReason.QuotaFilled;
        SaveCurrentMoney();
        SetState(GameState.GameOver);
        OnGameOver?.Invoke(LastEndReason);
        SoundManager.Instance?.PlayBGM(SoundManager.BGMType.GameOver);
    }

    // ─────────────────────────────────────────────────────────────────────────
    void OnPlayerDied()
    {
        if (CurrentState == GameState.GameOver) return;
        LastEndReason = EndReason.PlayerDead;
        SaveCurrentMoney();
        SetState(GameState.GameOver);
        OnGameOver?.Invoke(LastEndReason);
        SoundManager.Instance?.PlayBGM(SoundManager.BGMType.GameOver);
    }

    void SaveCurrentMoney()
    {
        if (PlayerStats.Instance != null)
            _savedMoney = PlayerStats.Instance.currentMoney;
    }

    void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
        Debug.Log($"[GameManager] State → {newState}");
    }

    // ─────────────────────────────────────────────────────────────────────────
    public bool IsInMaze2   => CurrentState == GameState.Maze2;
    public float GetStage2Quota() => stage2Quota;
    public float GetSavedMoney()  => _savedMoney;
}
