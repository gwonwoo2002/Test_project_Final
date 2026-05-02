using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Door 오브젝트에 부착.
// Box Collider (IsTrigger ON) — 플레이어 감지 범위
// teleportTarget: 도착할 위치 (Empty Transform)
// pressEText: Canvas의 HoldFText TMP 연결.
public class DoorInteraction : MonoBehaviour
{
    [Header("Teleport")]
    public Transform teleportTarget;

    [Header("UI")]
    public TextMeshProUGUI pressEText;

    [Header("감지 범위")]
    public float interactDistance = 3f;

    private const float HoldTime     = 2f;
    private const float CooldownTime = 3f;

    public float HoldProgress        => HoldTime > 0f ? holdTimer / HoldTime : 0f;
    public bool  CanInteract         => playerInRange && cooldownTimer <= 0f;
    public static bool IsHoldingDoor { get; private set; }

    private bool  playerInRange   = false;
    private float holdTimer       = 0f;
    private static float cooldownTimer = 0f;

    private Transform         playerTransform;
    private CharacterController playerController;

    void Start()
    {
        if (pressEText != null)
            pressEText.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange      = true;
        playerTransform    = other.transform;
        playerController   = other.GetComponent<CharacterController>();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInRange    = false;
        playerTransform  = null;
        playerController = null;
        holdTimer        = 0f;
        IsHoldingDoor    = false;

        if (pressEText != null)
            pressEText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        bool active = CanInteract;

        if (pressEText != null)
        {
            pressEText.gameObject.SetActive(active);
            if (active) pressEText.text = "Hold F";
        }

        if (!active)
        {
            holdTimer     = 0f;
            IsHoldingDoor = false;
            return;
        }

        if (Keyboard.current == null) return;

        if (Keyboard.current.fKey.isPressed)
        {
            IsHoldingDoor = true;
            holdTimer += Time.deltaTime;
            if (holdTimer >= HoldTime)
            {
                IsHoldingDoor = false;
                holdTimer     = 0f;
                TeleportPlayer();
            }
        }
        else
        {
            IsHoldingDoor = false;
            holdTimer     = 0f;
        }
    }

    void TeleportPlayer()
    {
        if (teleportTarget == null)
        {
            Debug.LogWarning("[DoorInteraction] teleportTarget 미설정!");
            return;
        }

        if (playerController != null) playerController.enabled = false;
        playerTransform.position = teleportTarget.position;
        if (playerController != null) playerController.enabled = true;

        playerInRange    = false;
        playerTransform  = null;
        playerController = null;
        holdTimer        = 0f;
        IsHoldingDoor    = false;
        cooldownTimer    = CooldownTime;

        if (pressEText != null)
            pressEText.gameObject.SetActive(false);

        Debug.Log($"[DoorInteraction] 텔레포트 → {teleportTarget.position}");
    }
}
