using UnityEngine;
using UnityEngine.UI;

// Canvas 자식 오브젝트에 부착.
// crosshairImage: Crosshair Image 컴포넌트 연결.
//   - Sprite 지정 시 해당 이미지 사용
//   - Sprite 미지정 시 흰 점(dot) 텍스처 자동 생성
// canvas: 부모 Canvas 연결 (좌표 변환용)
public class CrosshairUI : MonoBehaviour
{
    [Header("링크")]
    public Image  crosshairImage;
    public Canvas canvas;

    [Header("설정")]
    public float size  = 16f;
    public Color color = Color.white;

    private RectTransform rt;

    void Start()
    {
        if (crosshairImage == null) return;

        // Sprite 미지정 시 흰 점 텍스처 자동 생성
        if (crosshairImage.sprite == null)
            crosshairImage.sprite = MakeDotSprite(32);

        crosshairImage.color = color;

        rt             = crosshairImage.rectTransform;
        rt.anchorMin   = new Vector2(0.5f, 0.5f);
        rt.anchorMax   = new Vector2(0.5f, 0.5f);
        rt.sizeDelta   = new Vector2(size, size);

        // 시스템 커서 숨김, 화면 안에서만 이동
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible   = false;
    }

    void Update()
    {
        if (rt == null || canvas == null) return;

        // 마우스 스크린 좌표 → Canvas 로컬 좌표 변환
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.GetComponent<RectTransform>(),
            Input.mousePosition,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out Vector2 localPos
        );

        rt.anchoredPosition = localPos;
    }

    // 원형 점 텍스처 생성 (Anti-aliasing 포함)
    Sprite MakeDotSprite(int texSize)
    {
        Texture2D tex = new Texture2D(texSize, texSize, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float center = texSize * 0.5f;
        float radius = texSize * 0.5f;

        for (int y = 0; y < texSize; y++)
        {
            for (int x = 0; x < texSize; x++)
            {
                float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(center, center));
                float alpha = Mathf.Clamp01(radius - dist);   // 경계 1px 부드럽게
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, texSize, texSize), new Vector2(0.5f, 0.5f));
    }
}
