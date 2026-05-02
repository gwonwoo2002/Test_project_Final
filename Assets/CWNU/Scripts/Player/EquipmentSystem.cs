using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player 오브젝트에 부착.
/// 1키: 흡입기(Scanner) 장착  /  G키: 장착 해제
/// 슬롯1에 Scanner를 고정 등록 (1번칸 Scanner 고정 정책).
/// </summary>
public class EquipmentSystem : MonoBehaviour
{
    [Header("References")]
    public GameObject absorberModel;  // 흡입기 모델

    [Header("Scanner 인벤토리 등록 (선택)")]
    [Tooltip("Scanner를 인벤토리 슬롯1에 등록하기 위한 ItemData")]
    public ItemData scannerItemData;
    [Tooltip("HUD 디스플레이용 게임오브젝트 (없으면 absorberModel 사용)")]
    public GameObject scannerDisplayObject;

    public bool IsEquipped { get; private set; }

    private ItemHolder _itemHolder;

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        _itemHolder = GetComponent<ItemHolder>();
    }

    void Start()
    {
        // 슬롯1에 Scanner 고정 등록
        RegisterScannerToInventory();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            _itemHolder?.ForcePutDown();    // 손에 든 아이템 내려놓기
            SetEquipped(true);
            SoundManager.Instance?.PlaySFX(SoundManager.SFXType.ScannerBeep);
        }
        else if (Keyboard.current.gKey.wasPressedThisFrame          ||
                 Keyboard.current.digit2Key.wasPressedThisFrame      ||
                 Keyboard.current.digit3Key.wasPressedThisFrame      ||
                 Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            SetEquipped(false);
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    public void SetEquipped(bool equipped)
    {
        IsEquipped = equipped;
        if (absorberModel != null)
            absorberModel.SetActive(IsEquipped);
    }

    void RegisterScannerToInventory()
    {
        if (InventoryManager.Instance == null) return;
        if (scannerItemData == null)
        {
            Debug.LogWarning("[EquipmentSystem] scannerItemData가 없습니다. Inspector에서 할당하세요.");
            return;
        }

        GameObject displayObj = scannerDisplayObject != null ? scannerDisplayObject : absorberModel;
        InventoryManager.Instance.RegisterScanner(scannerItemData, displayObj);
    }
}
