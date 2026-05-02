using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Canvas > InventoryHUD 오브젝트에 부착.
/// 슬롯 1~3 (Key 2~4 아이템 슬롯) 자동 갱신.
///
/// [Scene 설정]
///   slots 배열 크기 = 3
///   slots[0] → 슬롯1 UI (Key 2)
///   slots[1] → 슬롯2 UI (Key 3)
///   slots[2] → 슬롯3 UI (Key 4)
/// </summary>
public class InventoryHUDUI : MonoBehaviour
{
    [System.Serializable]
    public class SlotUI
    {
        public Image           iconImage;
        public TextMeshProUGUI itemNameText;
    }

    [Header("아이템 슬롯 UI (Key2~Key4 순서)")]
    public SlotUI[] slots = new SlotUI[3];

    [Header("빈 슬롯 색상")]
    public Color emptyColor = new Color(1f, 1f, 1f, 0.15f);

    void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
    }

    void Refresh()
    {
        if (InventoryManager.Instance == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            int inventoryIndex = InventoryManager.FirstItemSlot + i;  // 1, 2, 3
            ItemData item = InventoryManager.Instance.GetItem(inventoryIndex);
            SlotUI slot = slots[i];
            if (slot == null) continue;

            if (slot.iconImage != null)
            {
                bool hasIcon = item != null && item.icon != null;
                slot.iconImage.sprite = hasIcon ? item.icon : null;
                slot.iconImage.color  = hasIcon ? Color.white : emptyColor;
            }

        }
    }
}
