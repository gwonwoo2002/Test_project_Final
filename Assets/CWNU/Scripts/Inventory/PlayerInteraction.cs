using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float pickupRange = 2f;
    public LayerMask itemLayer;

    [Header("Equipment")]
    public EquipmentSystem equipmentSystem; // 비워두면 Awake에서 자동 연결

    [Header("UI")]
    public TextMeshProUGUI pressEText; // Inspector에서 연결

    private bool IsAbsorberEquipped => equipmentSystem != null && equipmentSystem.IsEquipped;

    private void Awake()
    {
        if (equipmentSystem == null)
            equipmentSystem = GetComponent<EquipmentSystem>();
    }

    private void Update()
    {
        ItemPickup nearest = FindNearestItem();

        if (pressEText != null)
        {
            pressEText.gameObject.SetActive(false);
        }

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame
            && nearest != null && !IsAbsorberEquipped)
            nearest.Pickup();
    }

    private ItemPickup FindNearestItem()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange, itemLayer);

        float closest = float.MaxValue;
        ItemPickup target = null;

        foreach (var hit in hits)
        {
            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < closest)
            {
                var pickup = hit.GetComponent<ItemPickup>();
                if (pickup != null)
                {
                    closest = dist;
                    target = pickup;
                }
            }
        }

        return target;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
