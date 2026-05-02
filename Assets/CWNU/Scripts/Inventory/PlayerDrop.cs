using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Player 오브젝트에 부착.
/// Key 2~4를 0.7초 홀드하면 해당 아이템 슬롯(1~3) 아이템을 바닥에 드롭.
/// (Key 1 = Scanner는 드롭 불가)
/// </summary>
public class PlayerDrop : MonoBehaviour
{
    public float dropDistance = 1.5f;

    // Key 2→슬롯1, Key 3→슬롯2, Key 4→슬롯3
    private readonly Key[]   _keys      = { Key.Digit2, Key.Digit3, Key.Digit4 };
    private readonly float[] _holdTimes = new float[3];

    void Update()
    {
        if (Keyboard.current == null) return;

        for (int i = 0; i < _keys.Length; i++)
        {
            if (Keyboard.current[_keys[i]].isPressed)
            {
                _holdTimes[i] += Time.deltaTime;
                if (_holdTimes[i] >= 0.7f)
                {
                    int slotIdx = InventoryManager.FirstItemSlot + i;  // 1, 2, 3
                    InventoryManager.Instance?.DropItem(slotIdx, GetFloorDropPosition());
                    _holdTimes[i] = 0f;
                }
            }
            else
            {
                _holdTimes[i] = 0f;
            }
        }
    }

    Vector3 GetFloorDropPosition()
    {
        Vector3 dropPoint = transform.position + transform.forward * dropDistance;
        if (Physics.Raycast(dropPoint + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f))
            return hit.point + Vector3.up * 0.1f;
        return dropPoint;
    }
}
