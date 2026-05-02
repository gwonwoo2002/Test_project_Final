using UnityEngine;
using UnityEngine.InputSystem;

// Player 오브젝트에 부착.
// 흡입기 장착 중 카메라 Raycast로 아이템을 탐지.
// 탐지된 아이템 → 회색 반투명 (SetTargeted)
// 좌클릭 홀드 → 원형 게이지 증가 → 완료 시 흡입
public class AbsorberController : MonoBehaviour
{
    [Header("References")]
    public Camera          playerCamera;
    public EquipmentSystem equipmentSystem;

    [Header("Settings")]
    public float absorbRange = 5f;
    public float absorbTime  = 1.5f;

    // AbsorberGaugeUI에서 읽는 진행도 (0 ~ 1)
    public float GaugeProgress { get; private set; }

    // ScannerCrosshairUI에서 읽는 타겟 감지 여부
    public bool HasTarget => _currentTarget != null;

    // ScannerItemInfoUI에서 읽는 현재 타겟
    public ItemPickup CurrentTarget => _currentTarget;

    private float      _holdTimer;
    private ItemPickup _currentTarget;
    private ItemPickup _highlightedTarget;     // 현재 회색 처리된 타겟

    private void Awake()
    {
        if (equipmentSystem == null)
            equipmentSystem = GetComponent<EquipmentSystem>();
    }

    private void Update()
    {
        // 흡입기 미장착 시 하이라이트 해제 후 리셋
        if (equipmentSystem == null || !equipmentSystem.IsEquipped)
        {
            ClearHighlight();
            ResetGauge();
            _currentTarget = null;
            return;
        }

        ItemPickup target = GetTargetInSight();

        // ── 타겟 하이라이트 갱신 ────────────────────
        if (target != _highlightedTarget)
        {
            ClearHighlight();

            if (target != null)
            {
                var abs = target.GetComponent<AbsorbableItem>();
                if (abs == null) abs = target.gameObject.AddComponent<AbsorbableItem>();
                abs.SetTargeted();
                _highlightedTarget = target;
            }
        }

        // ── 타겟 변경 시 게이지 리셋 ────────────────
        if (target == null || target != _currentTarget)
        {
            ResetGauge();
            _currentTarget = target;
        }

        if (_currentTarget == null) return;

        // ── 좌클릭 홀드 → 게이지 충전 ───────────────
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            _holdTimer  += Time.deltaTime;
            GaugeProgress = Mathf.Clamp01(_holdTimer / absorbTime);

            if (_holdTimer >= absorbTime)
            {
                AbsorbItem(_currentTarget);
                ClearHighlight();
                ResetGauge();
                _currentTarget = null;
            }
        }
        else
        {
            ResetGauge();
        }
    }

    // ── 카메라 전방 Raycast로 흡입 가능 아이템 반환 ──
    private ItemPickup GetTargetInSight()
    {
        if (playerCamera == null) return null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, absorbRange)) return null;

        // 자식 Collider 감지 시 부모에서도 ItemPickup 탐색
        var pickup = hit.collider.GetComponent<ItemPickup>()
                  ?? hit.collider.GetComponentInParent<ItemPickup>();
        if (pickup == null) return null;

        var absorbable = pickup.GetComponent<AbsorbableItem>();
        if (absorbable != null && absorbable.IsAbsorbed) return null;

        return pickup;
    }

    private void AbsorbItem(ItemPickup pickup)
    {
        // 배터리 소모 체크 — 부족하면 추출 불가
        float price = pickup.itemData != null ? pickup.itemData.price : 0f;
        if (ScannerBattery.Instance != null && !ScannerBattery.Instance.TryDrainForExtraction(price))
        {
            Debug.Log("[Absorber] 배터리 부족 — 추출 불가.");
            return;
        }

        var absorbable = pickup.GetComponent<AbsorbableItem>();
        if (absorbable == null)
            absorbable = pickup.gameObject.AddComponent<AbsorbableItem>();

        absorbable.SetAbsorbed();   // 콜라이더 비활성화, 스케일 저장

        bool success = InventoryManager.Instance.AddItem(pickup.itemData, pickup.gameObject);
        if (!success)
        {
            absorbable.RestoreFromDrop();
            Debug.Log("[Absorber] 인벤토리가 가득 차 흡입 실패.");
        }
        else
        {
            Debug.Log($"[Absorber] {pickup.itemData?.itemName} 흡입 완료.");
        }
    }

    private void ClearHighlight()
    {
        if (_highlightedTarget == null) return;
        var abs = _highlightedTarget.GetComponent<AbsorbableItem>();
        // 흡수 완료된 아이템은 회색 효과 유지 (복원 스킵)
        if (abs != null && !abs.IsAbsorbed)
            abs.ClearTargeted();
        _highlightedTarget = null;
    }

    private void ResetGauge()
    {
        _holdTimer    = 0f;
        GaugeProgress = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(playerCamera.transform.position,
                       playerCamera.transform.forward * absorbRange);
    }
}
