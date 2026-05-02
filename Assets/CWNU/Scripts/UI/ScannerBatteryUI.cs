using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Scanner 배터리 바 UI — HUD Canvas에 상시 표시.
///
/// [Scene 설정]
/// 기존 HUD Canvas 하위에 추가:
///   BatteryBarRoot (Empty) ← 이 스크립트 부착
///     ├── BatteryBg   (Image) 진회색  Width:200 Height:14
///     └── BatteryFill (Image) Filled / Horizontal / Left
///         Width:200 Height:14
///
/// [Inspector]
///   batteryFill : BatteryFill Image
/// </summary>
public class ScannerBatteryUI : MonoBehaviour
{
    [Header("References")]
    public Image          batteryFill;
    public ScannerBattery battery;      // Inspector에서 Player의 ScannerBattery 직접 연결

    [Header("Colors")]
    public Color fullColor = new Color(0.2f, 0.9f, 0.3f, 1f);   // 초록
    public Color midColor  = new Color(1f,   0.8f, 0.1f, 1f);   // 노랑 (50% 이하)
    public Color lowColor  = new Color(1f,   0.2f, 0.1f, 1f);   // 빨강 (20% 이하)

    private ScannerBattery _battery;

    private float _fullWidth;
    private RectTransform _fillRect;

    void Start()
    {
        _battery = battery != null ? battery : ScannerBattery.Instance;

        if (batteryFill != null)
        {
            _fillRect       = batteryFill.GetComponent<RectTransform>();
            _fillRect.pivot = new Vector2(0f, 0.5f);   // 왼쪽 고정 → 오른쪽에서 왼쪽으로 줄어듦
            _fullWidth      = _fillRect.sizeDelta.x;
        }
    }

    void Update()
    {
        if (_battery == null) { _battery = battery != null ? battery : ScannerBattery.Instance; return; }
        if (_fillRect == null) return;

        float ratio = _battery.BatteryPercent;

        // 너비를 비율만큼 줄임
        _fillRect.sizeDelta = new Vector2(_fullWidth * ratio, _fillRect.sizeDelta.y);

        if (ratio <= 0.2f)
        {
            float blink = Mathf.Abs(Mathf.Sin(Time.time * 6f));
            batteryFill.color = Color.Lerp(lowColor, midColor * 0.6f, blink);
        }
        else if (ratio <= 0.5f)
        {
            batteryFill.color = Color.Lerp(lowColor, midColor, (ratio - 0.2f) / 0.3f);
        }
        else
        {
            batteryFill.color = Color.Lerp(midColor, fullColor, (ratio - 0.5f) / 0.5f);
        }
    }
}
