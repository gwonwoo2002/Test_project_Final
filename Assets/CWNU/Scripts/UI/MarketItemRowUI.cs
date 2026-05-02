using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// ItemRow 프리팹에 Add하는 컴포넌트.
/// 행 클릭 시 선택/해제 토글, 하이라이트 색 변경.
/// </summary>
public class MarketItemRowUI : MonoBehaviour
{
    [Header("UI 요소")]
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI priceText;
    public Image           highlightBackground;  // 선택 시 색 변경

    public Color selectedColor   = new Color(0.2f, 0.4f, 0.8f, 0.5f);
    public Color deselectedColor = new Color(1f,   1f,   1f,   0f);

    public bool IsSelected { get; private set; }
    public int  SlotIndex  { get; private set; }
    public int  ItemPrice  { get; private set; }

    private System.Action<MarketItemRowUI> _onToggle;

    // ─────────────────────────────────────────────────────────────────────
    public void Setup(ItemData item, int slotIndex, System.Action<MarketItemRowUI> onToggle)
    {
        SlotIndex = slotIndex;
        ItemPrice = item.price;
        _onToggle = onToggle;

        if (nameText  != null) nameText.text  = item.itemName;
        if (priceText != null) priceText.text = $"${item.price:N0}";

        SetSelected(false);

        Button btn = GetComponent<Button>();
        if (btn == null) btn = gameObject.AddComponent<Button>();
        btn.onClick.AddListener(Toggle);
    }

    public void Toggle()
    {
        SetSelected(!IsSelected);
        _onToggle?.Invoke(this);
    }

    public void SetSelected(bool value)
    {
        IsSelected = value;
        if (highlightBackground != null)
            highlightBackground.color = value ? selectedColor : deselectedColor;
    }
}
