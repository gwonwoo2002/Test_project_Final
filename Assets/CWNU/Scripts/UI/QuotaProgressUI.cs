using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 화면 상단에 항상 표시되는 할당량 진행 바.
/// PlayerStats.OnMoneyChanged 이벤트로 자동 갱신.
///
/// ── UI 구조 ─────────────────────────────────────────────────────────
/// Canvas > QuotaProgressUI
///   ├─ quotaBarBG   (Image - 회색 배경 바)
///   │    └─ quotaBarFill (Image - Filled/Horizontal, 초록→노랑→빨강)
///   ├─ quotaText    (TMP)  "$현재 / $목표"
///   └─ stageText    (TMP)  "Maze 1 Stage" / "Maze 2 Stage" 등
/// ─────────────────────────────────────────────────────────────────────
/// </summary>
public class QuotaProgressUI : MonoBehaviour
{
    [Header("UI 연결")]
    public Image           quotaBarFill;
    public TextMeshProUGUI quotaText;
    public TextMeshProUGUI stageText;

    [Header("색상")]
    public Color colorLow    = Color.green;
    public Color colorMid    = Color.yellow;
    public Color colorHigh   = Color.red;

    void OnEnable()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnMoneyChanged += RefreshBar;

        GameManager.OnStateChanged += RefreshStageLabel;
    }

    void OnDisable()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnMoneyChanged -= RefreshBar;

        GameManager.OnStateChanged -= RefreshStageLabel;
    }

    void Start()
    {
        if (PlayerStats.Instance != null)
            RefreshBar(PlayerStats.Instance.currentMoney, PlayerStats.Instance.goalMoney);

        if (GameManager.Instance != null)
            RefreshStageLabel(GameManager.Instance.CurrentState);
    }

    void RefreshBar(float current, float goal)
    {
        float ratio = goal > 0f ? Mathf.Clamp01(current / goal) : 0f;

        if (quotaBarFill != null)
        {
            quotaBarFill.fillAmount = ratio;
            quotaBarFill.color = ratio < 0.5f ? Color.Lerp(colorLow, colorMid, ratio * 2f)
                                               : Color.Lerp(colorMid, colorHigh, (ratio - 0.5f) * 2f);
        }

        if (quotaText != null)
            quotaText.text = $"${current:F0} / ${goal:F0}";
    }

    void RefreshStageLabel(GameManager.GameState state)
    {
        if (stageText == null) return;
        stageText.text = state switch
        {
            GameManager.GameState.Maze1      => "[ Maze 1 Stage ]",
            GameManager.GameState.Maze2      => "[ Maze 2 Stage ]",
            GameManager.GameState.MainStage  => "[ Main Stage ]",
            _                               => ""
        };
    }
}
