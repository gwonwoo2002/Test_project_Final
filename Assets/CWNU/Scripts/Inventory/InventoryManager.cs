using UnityEngine;

/// <summary>
/// 인벤토리 매니저 (싱글톤)
///
/// 슬롯 구성:
///   0 = Scanner (고정, Key 1)
///   1 = 아이템  (Key 2)
///   2 = 아이템  (Key 3)
///   3 = 아이템  (Key 4)
///
/// 무기 슬롯 없음.
/// </summary>
public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public const int SlotCount     = 4;
    public const int ScannerSlot   = 0;   // Key 1 고정
    public const int FirstItemSlot = 1;   // Key 2 ~ Key 4

    private ItemData[]   slots       = new ItemData[SlotCount];
    private GameObject[] slotObjects = new GameObject[SlotCount];

    public event System.Action      OnInventoryChanged;
    public event System.Action<int> OnItemDropped;

    [Header("아이템 디스플레이")]
    public Transform[] slotDisplayTransforms = new Transform[SlotCount];
    public float       displayScale          = 0.08f;

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start() => PrintInventory();

    // ─────────────────────────────────────────────────────────────────────
    bool IsLockedSlot(int i) => i == ScannerSlot;

    /// <summary>자유 슬롯(1~3)에 아이템 추가. 가득 차면 false.</summary>
    public bool AddItem(ItemData item, GameObject source)
    {
        for (int i = FirstItemSlot; i < SlotCount; i++)
        {
            if (slots[i] == null)
            {
                slots[i]       = item;
                slotObjects[i] = source;
                OnInventoryChanged?.Invoke();
                PrintInventory();
                return true;
            }
        }
        Debug.Log("인벤토리가 가득 찼습니다.");
        return false;
    }

    /// <summary>아이템을 월드에 드롭. Scanner 슬롯은 불가.</summary>
    public void DropItem(int slotIndex, Vector3 dropPosition)
    {
        if (IsLockedSlot(slotIndex)) return;
        if (slots[slotIndex] == null) return;

        GameObject obj = slotObjects[slotIndex];
        if (obj != null)
        {
            obj.GetComponent<AbsorbableItem>()?.RestoreFromDrop();
            obj.transform.SetParent(null);
            obj.transform.position = dropPosition;
            obj.SetActive(true);
        }

        slots[slotIndex]       = null;
        slotObjects[slotIndex] = null;
        OnInventoryChanged?.Invoke();
        OnItemDropped?.Invoke(slotIndex);
        PrintInventory();
    }

    /// <summary>판매 — 씬에서 완전 제거. Scanner 슬롯은 불가.</summary>
    public void SellItem(int slotIndex)
    {
        if (IsLockedSlot(slotIndex)) return;
        if (slots[slotIndex] == null) return;

        if (slotObjects[slotIndex] != null)
            Destroy(slotObjects[slotIndex]);

        slots[slotIndex]       = null;
        slotObjects[slotIndex] = null;
        OnInventoryChanged?.Invoke();
        PrintInventory();
    }

    /// <summary>EquipmentSystem에서 호출 — 슬롯0에 Scanner 고정 등록.</summary>
    public void RegisterScanner(ItemData item, GameObject displayObject)
    {
        slots[ScannerSlot]       = item;
        slotObjects[ScannerSlot] = displayObject;
        OnInventoryChanged?.Invoke();
        Debug.Log("[Inventory] Scanner → Slot 0 (Key 1)");
    }

    // ─────────────────────────────────────────────────────────────────────
    void PrintInventory()
    {
        string log = "[Inventory]";
        for (int i = 0; i < SlotCount; i++)
        {
            string label = i == ScannerSlot ? "Scanner" : $"Key{i + 1}";
            string name  = slots[i] != null ? slots[i].itemName : "비어있음";
            log += $" [{label}:{name}]";
        }
        Debug.Log(log);
    }

    // ─────────────────────────────────────────────────────────────────────
    public ItemData   GetItem(int i)     => i >= 0 && i < SlotCount ? slots[i]       : null;
    public GameObject GetSlotObject(int i) => i >= 0 && i < SlotCount ? slotObjects[i] : null;
    public Transform  GetSlotDisplayTransform(int i) =>
        i >= 0 && i < slotDisplayTransforms.Length ? slotDisplayTransforms[i] : null;

    /// <summary>인벤토리 슬롯 1~3의 아이템 총 가치 반환</summary>
    public float GetTotalInventoryValue()
    {
        float total = 0f;
        for (int i = FirstItemSlot; i < SlotCount; i++)
            if (slots[i] != null) total += slots[i].price;
        return total;
    }
}
