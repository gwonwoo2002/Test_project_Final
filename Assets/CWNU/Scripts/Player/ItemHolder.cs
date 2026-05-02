using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player 오브젝트에 부착.
/// Key 2 → 슬롯1 / Key 3 → 슬롯2 / Key 4 → 슬롯3  아이템을 오른손에 들거나 내려놓는다.
/// (Key 1 = Scanner는 EquipmentSystem이 담당)
/// </summary>
public class ItemHolder : MonoBehaviour
{
    [Header("오른손 위치")]
    public Transform handTransform;

    [Header("손에 들 때 설정")]
    public Vector3 holdOffset   = Vector3.zero;
    public Vector3 holdRotation = Vector3.zero;
    public float   holdScale    = 0.25f;

    private int        _heldSlot   = -1;
    private GameObject _heldObject;

    void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnItemDropped += OnSlotCleared;
    }

    void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnItemDropped -= OnSlotCleared;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Key 2→슬롯1, Key 3→슬롯2, Key 4→슬롯3
        if      (Keyboard.current.digit2Key.wasPressedThisFrame) TryHold(1);
        else if (Keyboard.current.digit3Key.wasPressedThisFrame) TryHold(2);
        else if (Keyboard.current.digit4Key.wasPressedThisFrame) TryHold(3);
    }

    void TryHold(int slotIndex)
    {
        if (InventoryManager.Instance == null) return;
        if (InventoryManager.Instance.GetItem(slotIndex) == null) return;

        if (_heldSlot == slotIndex) { PutDown(); return; }
        if (_heldObject != null) PutDown();

        GameObject obj = InventoryManager.Instance.GetSlotObject(slotIndex);
        if (obj == null) return;

        // 흡수(ghost) 상태 아이템은 손으로 집지 않음
        var absorbable = obj.GetComponent<AbsorbableItem>();
        if (absorbable != null && absorbable.IsAbsorbed) return;

        _heldSlot   = slotIndex;
        _heldObject = obj;
        obj.transform.SetParent(handTransform);
        obj.transform.localPosition = holdOffset;
        obj.transform.localRotation = Quaternion.Euler(holdRotation);
        obj.transform.localScale    = Vector3.one * holdScale;
    }

    void PutDown()
    {
        if (_heldObject == null) return;

        Transform slotDisplay = InventoryManager.Instance?.GetSlotDisplayTransform(_heldSlot);
        if (slotDisplay != null)
        {
            _heldObject.transform.SetParent(slotDisplay);
            _heldObject.transform.localPosition = Vector3.zero;
            _heldObject.transform.localRotation = Quaternion.identity;
            _heldObject.transform.localScale    = Vector3.one * (InventoryManager.Instance?.displayScale ?? 0.08f);
        }

        _heldObject = null;
        _heldSlot   = -1;
    }

    void OnSlotCleared(int slotIndex)
    {
        if (_heldSlot == slotIndex) { _heldObject = null; _heldSlot = -1; }
    }

    public void ForcePutDown() => PutDown();
}
