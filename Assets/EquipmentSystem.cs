using UnityEngine;
using UnityEngine.InputSystem;

// ══════════════════════════════════════════════
//  간단 장비 시스템 (단독 사용 가능)
//  1번 키: 흡입기 즉시 장착
//  G키:   흡입기 즉시 해제
// ══════════════════════════════════════════════
public class EquipmentSystem : MonoBehaviour
{
    [Header("흡입기 모델")]
    public GameObject absorberModel;

    private Animator animator;
    private bool isEquipped = false;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (absorberModel != null)
            absorberModel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[Key.Digit1].wasPressedThisFrame && !isEquipped)
        {
            Equip();
        }
        else if (Keyboard.current[Key.G].wasPressedThisFrame && isEquipped)
        {
            Unequip();
        }
    }

    private void Equip()
    {
        isEquipped = true;

        if (absorberModel != null)
            absorberModel.SetActive(true);

        animator.SetBool("IsEquipped", true);
        Debug.Log("[장비] 만능 흡입기 장착!");
    }

    private void Unequip()
    {
        isEquipped = false;

        if (absorberModel != null)
            absorberModel.SetActive(false);

        animator.SetBool("IsEquipped", false);
        Debug.Log("[장비] 만능 흡입기 해제!");
    }

    public bool IsEquipped => isEquipped;
}
