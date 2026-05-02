using UnityEngine;
using UnityEngine.UI;

// Canvas의 RawImage 오브젝트에 부착.
// rawImage 필드에 같은 오브젝트의 RawImage 컴포넌트 연결.
public class HeartBeatUI : MonoBehaviour
{
    [Header("References")]
    public RawImage rawImage;

    [Header("Texture Size")]
    public int texWidth  = 512;
    public int texHeight = 128;

    [Header("Colors")]
    public Color32 backgroundColor = new Color32(5,  10,  5,  255);
    public Color32 gridColor        = new Color32(20, 40, 20,  255);
    public Color32 lineColor        = new Color32(255, 30, 30, 255);

    [Header("Speed")]
    public float maxScrollSpeed = 90f;   // HP 100% 시 픽셀/초
    public float minScrollSpeed = 30f;   // HP 0%  시 픽셀/초

    private Texture2D    tex;
    private Color32[]    pixels;
    private float[]      waveBuffer;     // 각 열의 파형 높이 (0~1)
    private int          writeHead = 0;  // 다음 쓸 열
    private float        scrollAccum;
    private float        wavePhase;
    private AnimationCurve ecgCurve;

    // ── 초기화 ──────────────────────────────────────────
    void Start()
    {
        BuildECGCurve();

        tex = new Texture2D(texWidth, texHeight, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode   = TextureWrapMode.Clamp;

        pixels     = new Color32[texWidth * texHeight];
        waveBuffer = new float[texWidth];

        for (int i = 0; i < texWidth; i++)
            waveBuffer[i] = 0.5f;

        DrawTexture();
        rawImage.texture = tex;
    }

    // ECG PQRST 파형 커브 정의
    void BuildECGCurve()
    {
        ecgCurve = new AnimationCurve(new Keyframe[]
        {
            new Keyframe(0.00f,  0.00f),
            new Keyframe(0.08f,  0.00f),
            // P wave
            new Keyframe(0.12f,  0.13f),
            new Keyframe(0.18f,  0.00f),
            // PR segment
            new Keyframe(0.27f,  0.00f),
            // Q
            new Keyframe(0.30f, -0.09f),
            // R spike
            new Keyframe(0.33f,  0.88f),
            // S
            new Keyframe(0.37f, -0.13f),
            // ST segment
            new Keyframe(0.43f,  0.00f),
            new Keyframe(0.52f,  0.00f),
            // T wave
            new Keyframe(0.62f,  0.22f),
            new Keyframe(0.72f,  0.00f),
            new Keyframe(1.00f,  0.00f),
        });

        // 모든 키 탄젠트 부드럽게
        for (int i = 0; i < ecgCurve.length; i++)
            ecgCurve.SmoothTangents(i, 0f);
    }

    float SampleECG(float phase)
    {
        float v = ecgCurve.Evaluate(phase % 1f);
        return Mathf.Clamp01(0.5f + v * 0.42f);
    }

    // ── 매 프레임 업데이트 ────────────────────────────────
    void Update()
    {
        float hpRatio = (PlayerStats.Instance != null)
            ? PlayerStats.Instance.currentHP / PlayerStats.Instance.maxHP
            : 1f;

        float speed = Mathf.Lerp(minScrollSpeed, maxScrollSpeed, hpRatio);

        // 스크롤 누적 → 정수 스텝 처리
        scrollAccum += speed * Time.deltaTime;
        int steps = Mathf.FloorToInt(scrollAccum);
        scrollAccum -= steps;

        float phaseStep = 1f / texWidth;
        for (int i = 0; i < steps; i++)
        {
            wavePhase += phaseStep;
            waveBuffer[writeHead] = SampleECG(wavePhase);
            writeHead = (writeHead + 1) % texWidth;
        }

        // HP 낮으면 빨간 깜빡임
        if (hpRatio <= 0.3f)
        {
            float pulse = Mathf.Abs(Mathf.Sin(Time.time * 4f));
            lineColor = new Color32(255, (byte)(30 * pulse), (byte)(30 * pulse), 255);
        }
        else
        {
            lineColor = new Color32(255, 30, 30, 255);
        }

        DrawTexture();
    }

    // ── 텍스처 그리기 ─────────────────────────────────────
    void DrawTexture()
    {
        // 배경 클리어
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = backgroundColor;

        // 그리드
        int gridCols = 8;
        int gridRows = 4;
        for (int x = 0; x < texWidth; x++)
        {
            if (x % (texWidth / gridCols) == 0)
                for (int y = 0; y < texHeight; y++)
                    pixels[y * texWidth + x] = gridColor;
        }
        for (int y = 0; y < texHeight; y++)
        {
            if (y % (texHeight / gridRows) == 0)
                for (int x = 0; x < texWidth; x++)
                    pixels[y * texWidth + x] = gridColor;
        }

        // 지우개 커서 (writeHead 앞 10열 어둡게)
        int eraseWidth = 10;
        for (int e = 0; e < eraseWidth; e++)
        {
            int col = (writeHead + e) % texWidth;
            for (int y = 0; y < texHeight; y++)
                pixels[y * texWidth + col] = backgroundColor;
        }

        // 파형 그리기 (글로우 포함)
        for (int col = 0; col < texWidth; col++)
        {
            // 지우개 구간은 건너뜀
            bool inErase = false;
            for (int e = 0; e < eraseWidth; e++)
                if (col == (writeHead + e) % texWidth) { inErase = true; break; }
            if (inErase) continue;

            int bufIdx = (writeHead + eraseWidth + col) % texWidth;
            float v    = waveBuffer[bufIdx];
            int centerY = Mathf.Clamp(Mathf.RoundToInt(v * (texHeight - 1)), 0, texHeight - 1);

            // 외곽 글로우
            int glowRadius = 5;
            for (int dy = -glowRadius; dy <= glowRadius; dy++)
            {
                int py = centerY + dy;
                if (py < 0 || py >= texHeight) continue;

                float falloff = 1f - (Mathf.Abs(dy) / (float)(glowRadius + 1));
                byte  alpha   = (byte)(falloff * falloff * 160);
                pixels[py * texWidth + col] = new Color32(lineColor.r, lineColor.g, lineColor.b, alpha);
            }

            // 코어 라인 (밝은 흰빛)
            pixels[centerY * texWidth + col] = new Color32(255, 220, 220, 255);
            if (centerY + 1 < texHeight)
                pixels[(centerY + 1) * texWidth + col] = new Color32(255, 180, 180, 220);
            if (centerY - 1 >= 0)
                pixels[(centerY - 1) * texWidth + col] = new Color32(255, 180, 180, 220);
        }

        tex.SetPixels32(pixels);
        tex.Apply(false);
    }
}
