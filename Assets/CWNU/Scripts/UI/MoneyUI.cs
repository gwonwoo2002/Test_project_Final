using UnityEngine;
using TMPro;

/// <summary>
/// HUD MoneyText — 현재 보유 금액만 표시. (예: $30)
/// </summary>
public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;

    void OnEnable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
    }

    void Start()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
            InventoryManager.Instance.OnInventoryChanged += Refresh;
        }
        Refresh();
    }

    void Refresh()
    {
        if (moneyText == null || InventoryManager.Instance == null) return;
        float value = InventoryManager.Instance.GetTotalInventoryValue();
        moneyText.text = $"ItemValue : ${(int)value}";
    }
}
