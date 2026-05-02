using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Scanner 배터리 교환기.
/// 범위 내 진입 → "BatteryExchange" 텍스트 표시 + PlayerDrop 비활성화.
/// Key 2~4 홀드 0.7초 → 해당 슬롯 아이템을 배터리로 교환.
/// 범위 이탈 → 텍스트 숨김 + PlayerDrop 복구.
///
/// [Scene 설정]
/// - 임의 GameObject에 이 스크립트 Add
/// - promptText : "BatteryExchange" 표시할 TMP (Canvas World Space 또는 HUD)
/// </summary>
public class ScannerBatteryExchanger : MonoBehaviour
{
    [Header("상호작용 설정")]
    public float interactRange = 2f;

    [Header("UI 연결 (선택)")]
    public TextMeshProUGUI promptText;
    public string promptMessage = "BatteryExchange\n[ 2 / 3 / 4 ] Hold";

    // Key 2→슬롯1, Key 3→슬롯2, Key 4→슬롯3
    private readonly Key[]   _keys      = { Key.Digit2, Key.Digit3, Key.Digit4 };
    private readonly float[] _holdTimes = new float[3];
    private const float      HoldThreshold = 0.7f;

    private Transform  _player;
    private PlayerDrop _playerDrop;
    private bool       _playerInRange;

    // ─────────────────────────────────────────────────────────────────────
    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            _player     = p.transform;
            _playerDrop = p.GetComponent<PlayerDrop>();
        }

        if (promptText != null) promptText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (_player == null) return;

        bool inRange = Vector3.Distance(transform.position, _player.position) <= interactRange;

        // 범위 진입 / 이탈 처리
        if (inRange != _playerInRange)
        {
            _playerInRange = inRange;

            if (promptText != null)
            {
                promptText.text = promptMessage;
                promptText.gameObject.SetActive(inRange);
            }

            // 범위 안: 드롭 비활성화 / 범위 밖: 드롭 복구
            if (_playerDrop != null)
                _playerDrop.enabled = !inRange;

            // 범위 이탈 시 홀드 타이머 초기화
            if (!inRange)
                ResetAllTimers();
        }

        if (!_playerInRange) return;

        // Key 2~4 홀드 → 슬롯 교환
        if (Keyboard.current == null) return;

        for (int i = 0; i < _keys.Length; i++)
        {
            int slotIdx = InventoryManager.FirstItemSlot + i;   // 1, 2, 3

            if (Keyboard.current[_keys[i]].isPressed)
            {
                // 해당 슬롯에 아이템 없으면 무시
                if (InventoryManager.Instance?.GetItem(slotIdx) == null)
                {
                    _holdTimes[i] = 0f;
                    continue;
                }

                _holdTimes[i] += Time.deltaTime;

                if (_holdTimes[i] >= HoldThreshold)
                {
                    ExchangeSlot(slotIdx);
                    _holdTimes[i] = 0f;
                }
            }
            else
            {
                _holdTimes[i] = 0f;
            }
        }
    }

    // ─────────────────────────────────────────────────────────────────────
    void ExchangeSlot(int slotIdx)
    {
        var inventory = InventoryManager.Instance;
        var battery   = ScannerBattery.Instance;
        if (inventory == null || battery == null) return;

        ItemData item = inventory.GetItem(slotIdx);
        if (item == null) return;

        float value = item.price;
        inventory.SellItem(slotIdx);        // 인벤토리에서 제거
        battery.ChargeFromValue(value);     // 배터리 충전
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.ScannerBeep);

        Debug.Log($"[BatteryExchanger] 슬롯{slotIdx} '{item.itemName}'(${value}) → 배터리 +{value}");
    }

    void ResetAllTimers()
    {
        for (int i = 0; i < _holdTimes.Length; i++)
            _holdTimes[i] = 0f;
    }

    // ─────────────────────────────────────────────────────────────────────
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
