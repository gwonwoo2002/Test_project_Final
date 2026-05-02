using UnityEngine;
using TMPro;

// Canvas 자식에 부착.
// Scanner로 아이템 조준 시 이름 + 가격 텍스트 표시.
//
// [Scene 설정]
// Canvas > ScannerItemInfo (TextMeshProUGUI)
//   └── ScannerItemInfoUI.cs 부착
//       - infoText         : 위 TMP 연결
//       - absorberController : Player의 AbsorberController 연결
public class ScannerItemInfoUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI   infoText;
    public AbsorberController absorberController;

    private void Update()
    {
        if (infoText == null || absorberController == null) return;

        ItemPickup target = absorberController.CurrentTarget;

        if (target != null && target.itemData != null)
        {
            infoText.enabled = true;
            infoText.text = $"{target.itemData.itemName}  ${target.itemData.price}";
        }
        else
        {
            infoText.enabled = false;
        }
    }
}
