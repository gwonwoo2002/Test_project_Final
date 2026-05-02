using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 게임 종료 화면 (할당량 달성 / 플레이어 사망 양쪽 모두 처리).
/// GameManager.OnGameOver 이벤트를 수신하여 자동으로 활성화됨.
///
/// 씬에 항상 존재하는 오버레이 Canvas에 배치.
/// Panel을 기본 비활성화 → 게임오버 시 활성화.
///
/// 필요한 오브젝트:
///   Canvas (ScreenSpace-Overlay) > GameOverPanel
///     - resultTitleText (TMP)   : "목표 달성!" / "사망"
///     - resultDetailText (TMP)  : 최종 금액 / 스테이지 정보
///     - finalMoneyText (TMP)    : "$XXX / $XXX"
///     - restartButton (Button)  : 다시 시작
///     - mainMenuButton (Button) : 메인으로
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [Header("UI 연결")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI resultTitleText;
    public TextMeshProUGUI resultDetailText;
    public TextMeshProUGUI finalMoneyText;
    public Button restartButton;
    public Button mainMenuButton;

    [Header("결과 텍스트")]
    public string quotaSuccessTitle  = "목표 달성!";
    public string quotaSuccessDetail = "모든 할당량을 채웠습니다.";
    public string deathTitle         = "사망";
    public string deathDetail        = "몬스터에게 당했습니다.";

    void OnEnable()
    {
        GameManager.OnGameOver += HandleGameOver;
    }

    void OnDisable()
    {
        GameManager.OnGameOver -= HandleGameOver;
    }

    void Start()
    {
        gameOverPanel?.SetActive(false);

        restartButton?.onClick.AddListener(OnRestart);
        mainMenuButton?.onClick.AddListener(OnMainMenu);
    }

    void HandleGameOver(GameManager.EndReason reason)
    {
        gameOverPanel?.SetActive(true);

        // 커서 표시
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        // 금액 표시
        float money = GameManager.Instance != null
            ? GameManager.Instance.GetSavedMoney()
            : (PlayerStats.Instance?.currentMoney ?? 0f);
        float goal  = GameManager.Instance != null
            ? GameManager.Instance.GetStage2Quota()
            : (PlayerStats.Instance?.goalMoney ?? 0f);

        if (finalMoneyText != null)
            finalMoneyText.text = $"${money:F0} / ${goal:F0}";

        bool isSuccess = reason == GameManager.EndReason.QuotaFilled;

        if (resultTitleText  != null) resultTitleText.text  = isSuccess ? quotaSuccessTitle  : deathTitle;
        if (resultDetailText != null) resultDetailText.text = isSuccess ? quotaSuccessDetail : deathDetail;

        SoundManager.Instance?.PlaySFX(isSuccess
            ? SoundManager.SFXType.QuotaFilled
            : SoundManager.SFXType.PlayerDead);
    }

    void OnRestart()
    {
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.UIClick);
        gameOverPanel?.SetActive(false);
        GameManager.Instance?.StartNewGame();
    }

    void OnMainMenu()
    {
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.UIClick);
        gameOverPanel?.SetActive(false);
        GameManager.Instance?.ReturnToMainMenu();
    }
}
