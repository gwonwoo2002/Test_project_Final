using UnityEngine;
using UnityEngine.InputSystem;

// Player 오브젝트에 부착. CharacterController 필수.
// WASD 이동, Space 점프, Left Shift 스프린트, Tab 흡입기 장착 토글.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed  = 4f;
    public float sprintSpeed = 7f;
    public float jumpHeight = 1.2f;
    public float gravity    = -19.6f;

    [Header("Stun")]
    public float stunDuration = 1f;

    private CharacterController _cc;
    private Vector3 _velocity;
    private bool    _isStunned;
    private float   _stunTimer;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        HandleGravity();

        if (_isStunned)
        {
            _stunTimer -= Time.deltaTime;
            if (_stunTimer <= 0f) _isStunned = false;
            return; // 스턴 중 이동 불가
        }

        HandleMovement();
    }

    void HandleMovement()
    {
        if (Keyboard.current == null) return;

        // ── 입력 수집 ──────────────────────────
        float h = 0f, v = 0f;
        if (Keyboard.current.wKey.isPressed) v += 1f;
        if (Keyboard.current.sKey.isPressed) v -= 1f;
        if (Keyboard.current.dKey.isPressed) h += 1f;
        if (Keyboard.current.aKey.isPressed) h -= 1f;

        bool wantSprint = Keyboard.current.leftShiftKey.isPressed;

        // 점프
        if (Keyboard.current.spaceKey.wasPressedThisFrame && _cc.isGrounded)
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // ── 스프린트 & 스태미나 ────────────────
        bool canSprint = wantSprint && v > 0f       // 앞으로 달릴 때만
                      && PlayerStats.Instance != null
                      && PlayerStats.Instance.CanSprint();

        PlayerStats.Instance?.UpdateStamina(canSprint);

        // ── 이동 ──────────────────────────────
        float speed = canSprint ? sprintSpeed : walkSpeed;
        Vector3 move = transform.right * h + transform.forward * v;
        if (move.sqrMagnitude > 1f) move.Normalize();

        _cc.Move(move * speed * Time.deltaTime);
    }

    void HandleGravity()
    {
        if (_cc.isGrounded && _velocity.y < 0f)
            _velocity.y = -2f;

        _velocity.y += gravity * Time.deltaTime;
        _cc.Move(_velocity * Time.deltaTime);
    }

    // MonsterAI 충돌 시 호출
    public void GetStunned(float duration)
    {
        _isStunned  = true;
        _stunTimer  = duration > 0f ? duration : stunDuration;
    }
}
