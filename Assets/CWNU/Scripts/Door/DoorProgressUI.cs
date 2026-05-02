using UnityEngine;
using UnityEngine.UI;

// Canvas 자식 오브젝트(DoorUI root)에 부착.
// door:           씬의 DoorInteraction 연결
// progressRing:   ProgressRingImage
//                 Image Type: Filled / Fill Method: Radial 360 / Fill Origin: Top / Clockwise ON
// backgroundRing: BackgroundRingImage
// CanvasGroup은 Start()에서 자동 추가됨 — 별도 추가 불필요
public class DoorProgressUI : MonoBehaviour
{
    [Header("링크")]
    public DoorInteraction door;
    public Image progressRing;
    public Image backgroundRing;

    [Header("색상 (진행도 0% → 50% → 100%)")]
    public Color colorStart = Color.white;
    public Color colorMid   = new Color(1f, 0.6f, 0f);
    public Color colorEnd   = new Color(1f, 0.15f, 0.15f);

    private CanvasGroup cg;

    void Start()
    {
        // CanvasGroup으로 통째로 제어 — 자동 추가
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();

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

    void Update()
    {
        if (door == null) { SetVisible(false); return; }

        bool inRange = door.CanInteract;
        SetVisible(inRange);

        if (!inRange) { ApplyFill(0f); return; }

        ApplyFill(door.HoldProgress);
    }

    void ApplyFill(float t)
    {
        if (progressRing == null) return;

        progressRing.fillAmount = t;

        Color c = t <= 0.5f
            ? Color.Lerp(colorStart, colorMid, t * 2f)
            : Color.Lerp(colorMid,   colorEnd, (t - 0.5f) * 2f);
        progressRing.color = c;
    }

    void SetVisible(bool show)
    {
        if (cg == null) return;
        cg.alpha          = show ? 1f : 0f;
        cg.blocksRaycasts = show;
    }
}
