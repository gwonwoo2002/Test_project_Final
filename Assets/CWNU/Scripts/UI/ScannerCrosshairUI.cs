using UnityEngine;
using UnityEngine.UI;

// Canvas 자식에 부착.
// Scanner(흡입기) 장착 중일 때만 표시.
// AbsorberController의 타겟 감지 여부에 따라 색상 전환.
//
// [Scene 설정]
// Canvas > ScannerCrosshair (Image, Anchor: Center)
//   └── 이 스크립트 부착
//       - crosshairImage : 위 Image 연결
//       - absorberController : Player의 AbsorberController 연결
//       - equipmentSystem   : Player의 EquipmentSystem 연결
public class ScannerCrosshairUI : MonoBehaviour
{
    [Header("References")]
    public Image             crosshairImage;
    public AbsorberController absorberController;
    public EquipmentSystem   equipmentSystem;

    [Header("상태별 색상")]
    public Color normalColor   = new Color(1f, 1f, 1f, 0.8f);   // 흰색 — 타겟 없음
    public Color targetedColor = new Color(0f, 1f, 0.4f, 1f);   // 초록 — 타겟 감지

    [Header("크기")]
    public float normalSize   = 12f;
    public float targetedSize = 18f;

    private RectTransform _rt;

    private void Start()
    {
        if (crosshairImage == null) return;

        _rt = crosshairImage.GetComponent<RectTransform>();

        // Sprite 미지정 시 십자(+) 텍스처 자동 생성
        if (crosshairImage.sprite == null)
            crosshairImage.sprite = MakeCrossSprite(32);

        // 화면 정중앙 고정
        _rt.anchorMin        = new Vector2(0.5f, 0.5f);
        _rt.anchorMax        = new Vector2(0.5f, 0.5f);
        _rt.anchoredPosition = Vector2.zero;
    }

    private void Update()
    {
        if (crosshairImage == null) return;

        // Scanner 장착 중일 때만 표시
        bool equipped  = equipmentSystem != null && equipmentSystem.IsEquipped;
        crosshairImage.gameObject.SetActive(equipped);
        if (!equipped) return;

        // Scanner 장착 중 + 타겟 감지 시 색상/크기 변경
        bool hasTarget = absorberController != null && absorberController.HasTarget;

        crosshairImage.color = hasTarget ? targetedColor : normalColor;
        float size = hasTarget ? targetedSize : normalSize;
        _rt.sizeDelta = new Vector2(size, size);
    }

    // 십자(+) 모양 텍스처 생성
    private Sprite MakeCrossSprite(int texSize)
    {
        Texture2D tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        // 전체 투명 초기화
        Color[] pixels = new Color[texSize * texSize];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = Color.clear;
        tex.SetPixels(pixels);

        int center    = texSize / 2;
        int thickness = Mathf.Max(1, texSize / 10);
        int armLength = texSize / 2 - 2;
        int gap       = texSize / 8;  // 중심 공백

        // 가로선
        for (int x = center - armLength; x <= center + armLength; x++)
        {
            if (x >= center - gap && x <= center + gap) continue;
            for (int t = -thickness / 2; t <= thickness / 2; t++)
                tex.SetPixel(x, center + t, Color.white);
        }

        // 세로선
        for (int y = center - armLength; y <= center + armLength; y++)
        {
            if (y >= center - gap && y <= center + gap) continue;
            for (int t = -thickness / 2; t <= thickness / 2; t++)
                tex.SetPixel(center + t, y, Color.white);
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, texSize, texSize), new Vector2(0.5f, 0.5f));
    }
}
