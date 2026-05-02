using UnityEngine;
using UnityEngine.Rendering;

// ItemPickup과 같은 오브젝트에 부착.
// Targeted  : 흡입 조준 중 → 회색 반투명 처리
// Absorbed  : 흡입 완료   → Collider 비활성화, 원래 스케일 저장
// RestoreFromDrop : 드롭 시 원상 복원
public class AbsorbableItem : MonoBehaviour
{
    public bool IsAbsorbed { get; private set; }
    public bool IsTargeted { get; private set; }
    public Vector3 OriginalScale { get; private set; }

    private Renderer[] _renderers;
    private Material[][] _originalMaterials;

    // ── 타겟팅 (조준 중 회색 반투명) ──────────────
    public void SetTargeted()
    {
        if (IsTargeted || IsAbsorbed) return;
        CacheRenderers();
        ApplyGhostMaterials(new Color(0.7f, 0.7f, 0.7f, 0.75f));
        IsTargeted = true;
    }

    public void ClearTargeted()
    {
        if (!IsTargeted) return;
        RestoreMaterials();
        IsTargeted = false;
    }

    // ── 흡입 완료 (회색 반투명 유지, Collider만 비활성화) ──
    public void SetAbsorbed()
    {
        if (IsAbsorbed) return;

        OriginalScale = transform.localScale;

        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        IsAbsorbed = true;
    }

    // ── 드롭 시 완전 복원 ──────────────────────────
    public void RestoreFromDrop()
    {
        if (!IsAbsorbed) return;

        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = true;

        if (OriginalScale != Vector3.zero)
            transform.localScale = OriginalScale;

        IsAbsorbed = false;
    }

    // ── 내부 헬퍼 ─────────────────────────────────
    private void CacheRenderers()
    {
        _renderers = GetComponentsInChildren<Renderer>();
        _originalMaterials = new Material[_renderers.Length][];
        for (int i = 0; i < _renderers.Length; i++)
            _originalMaterials[i] = _renderers[i].sharedMaterials;
    }

    private void ApplyGhostMaterials(Color ghostColor)
    {
        if (_renderers == null) return;
        for (int i = 0; i < _renderers.Length; i++)
        {
            var ghostMats = new Material[_originalMaterials[i].Length];
            for (int j = 0; j < ghostMats.Length; j++)
            {
                ghostMats[j] = new Material(_originalMaterials[i][j]);
                ApplyGhost(ghostMats[j], ghostColor);
            }
            _renderers[i].materials = ghostMats;
        }
    }

    private void RestoreMaterials()
    {
        if (_renderers == null) return;
        for (int i = 0; i < _renderers.Length; i++)
            if (_renderers[i] != null)
                _renderers[i].sharedMaterials = _originalMaterials[i];
    }

    private void ApplyGhost(Material mat, Color color)
    {
        // 색상 프로퍼티가 없는 셰이더는 투명 효과 스킵 (완전 투명 방지)
        bool hasColor = mat.HasProperty("_BaseColor") || mat.HasProperty("_Color");
        if (!hasColor) return;

        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;

        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        else mat.SetColor("_Color", color);
    }
}
