using UnityEngine;
using UnityEngine.UI;

public class PlayerHudImageUI : MonoBehaviour
{
    public Image hudImage;

    [Header("HP별 이미지 (인덱스 0 = HP4, 1 = HP3, 2 = HP2, 3 = HP1, 4 = HP0)")]
    public Sprite[] hudSprites = new Sprite[5];

    void Update()
    {
        if (PlayerStats.Instance == null || hudImage == null) return;

        int seg = PlayerStats.Instance.currentSegments;
        int index = Mathf.Clamp(4 - seg, 0, 4);
        hudImage.sprite = hudSprites[index];
    }
}
