using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Stamina 가로 바 UI — BatteryBarRoot와 동일한 RectTransform 너비 방식.
///
/// [Scene 설정]
/// HUD Canvas 하위:
///   StaminaBarRoot (Empty) ← 이 스크립트 부착
///     ├── StaminaBg   (Image) 진회색  Width:200 Height:14
///     └── StaminaFill (Image) 노란색
///         Width:200 Height:14  Pivot:(0, 0.5) → 오른쪽에서 왼쪽으로 줄어듦
///
/// [Inspector]
///   staminaFill : StaminaFill Image
/// </summary>
public class StaminaSliderUI : MonoBehaviour
{
    [Header("References")]
    public Image staminaFill;

    [Header("Colors")]
    public Color fullColor = new Color(1f, 0.92f, 0.1f, 1f);   // 노랑
    public Color lowColor  = new Color(1f, 0.35f, 0.0f, 1f);   // 주황 (25% 이하)

    private PlayerStats _stats;
    private RectTransform _fillRect;
    private float _fullWidth;

    void Start()
    {
        _stats = PlayerStats.Instance;

        if (staminaFill != null)
        {
            _fillRect       = staminaFill.GetComponent<RectTransform>();
            _fillRect.pivot = new Vector2(0f, 0.5f);
            _fullWidth      = _fillRect.sizeDelta.x;
        }
    }

    void Update()
    {
        if (_stats == null) { _stats = PlayerStats.Instance; return; }
        if (_fillRect == null) return;

        float ratio = Mathf.Clamp01(_stats.currentStamina / _stats.maxStamina);

        _fillRect.sizeDelta = new Vector2(_fullWidth * ratio, _fillRect.sizeDelta.y);

        if (ratio < 0.25f)
        {
            float blink = Mathf.Abs(Mathf.Sin(Time.time * 5f));
            staminaFill.color = Color.Lerp(lowColor, fullColor * 0.5f, blink);
        }
        else
        {
            staminaFill.color = Color.Lerp(lowColor, fullColor, (ratio - 0.25f) / 0.75f);
        }
    }
}
