using UnityEngine;
using UnityEngine.UI;

// Canvas 자식 오브젝트(AbsorberGauge root)에 부착.
// DoorProgressUI와 동일한 Radial 360 원형 게이지 방식.
//
// [Scene 설정]
// Canvas > AbsorberGauge  ← 이 스크립트 부착 (CanvasGroup 자동 추가됨)
//   ├── BackgroundRing  (Image — 회색 원형 배경)
//   └── ProgressRing    (Image — Filled / Radial 360 / Top / Clockwise)
//
// absorberController : Player의 AbsorberController 연결
public class AbsorberGaugeUI : MonoBehaviour
{
    [Header("링크")]
    public AbsorberController absorberController;
    public Image progressRing;
    public Image backgroundRing;

    [Header("색상 (진행도 0% → 50% → 100%)")]
    public Color colorStart = Color.white;
    public Color colorMid   = new Color(1f, 0.6f, 0f);
    public Color colorEnd   = new Color(1f, 0.15f, 0.15f);

    private CanvasGroup _cg;

    private void Start()
    {
        _cg = GetComponent<CanvasGroup>();
        if (_cg == null) _cg = gameObject.AddComponent<CanvasGroup>();

        if (progressRing != null)
        {
            progressRing.type          = Image.Type.Filled;
            progressRing.fillMethod    = Image.FillMethod.Radial360;
            progressRing.fillOrigin    = (int)Image.Origin360.Top;
            progressRing.fillClockwise = true;
            progressRing.fillAmount    = 0f;
        }

        SetVisible(false);
        ApplyFill(0f);
    }

    private void Update()
    {
        if (absorberController == null) { SetVisible(false); return; }

        bool hasTarget = absorberController.HasTarget;
        SetVisible(hasTarget);

        if (!hasTarget) { ApplyFill(0f); return; }

        ApplyFill(absorberController.GaugeProgress);
    }

    private void ApplyFill(float t)
    {
        if (progressRing == null) return;

        progressRing.fillAmount = t;

        Color c = t <= 0.5f
            ? Color.Lerp(colorStart, colorMid, t * 2f)
            : Color.Lerp(colorMid,   colorEnd, (t - 0.5f) * 2f);
        progressRing.color = c;
    }

    private void SetVisible(bool show)
    {
        if (_cg == null) return;
        _cg.alpha          = show ? 1f : 0f;
        _cg.blocksRaycasts = false;
    }
}
