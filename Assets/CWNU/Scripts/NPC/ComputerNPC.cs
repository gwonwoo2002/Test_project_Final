using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// MainStage에 놓이는 컴퓨터 NPC.
/// 플레이어가 범위 내에서 E키 → MarketUI 열기/닫기.
///
/// ── 컴포넌트 설정 ────────────────────────────────────────────────────
/// - 이 스크립트를 컴퓨터 모델 오브젝트에 Add
/// - interactRange = 상호작용 거리 (기본 2m)
/// - promptText    = "E : 시장 열기" 텍스트 UI 연결
/// - MarketUI는 씬에 별도 Canvas로 배치 후 MarketUI.Instance 자동 참조
/// ─────────────────────────────────────────────────────────────────────
/// </summary>
public class ComputerNPC : MonoBehaviour
{
    [Header("상호작용 설정")]
    public float interactRange = 2f;
    public KeyCode interactKey = KeyCode.E;

    [Header("UI 연결")]
    [Tooltip("플레이어 화면에 표시할 'E : 시장 열기' 프롬프트 텍스트")]
    public TextMeshProUGUI promptText;
    public string promptMessage = "[ E ] 시장 열기";

    private Transform _player;
    private bool _playerInRange = false;

    // ─────────────────────────────────────────────────────────────────────
    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;

        if (promptText != null) promptText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (_player == null) return;

        float dist = Vector3.Distance(transform.position, _player.position);
        bool inRange = dist <= interactRange;

        // 범위 진입/이탈
        if (inRange != _playerInRange)
        {
            _playerInRange = inRange;
            if (promptText != null)
            {
                promptText.text = promptMessage;
                promptText.gameObject.SetActive(inRange);
            }

            // 범위 이탈 시 UI 닫기
            if (!inRange && MarketUI.Instance != null && MarketUI.Instance.IsOpen)
                MarketUI.Instance.CloseMarket();
        }

        if (!_playerInRange) return;

        // E키 입력 → 시장 토글
        if (Keyboard.current != null ? Keyboard.current.eKey.wasPressedThisFrame : Input.GetKeyDown(interactKey))
        {
            if (MarketUI.Instance == null) return;

            if (MarketUI.Instance.IsOpen)
                MarketUI.Instance.CloseMarket();
            else
                MarketUI.Instance.OpenMarket();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}
