using UnityEngine;
using UnityEngine.InputSystem;

// 카메라 오브젝트에 부착.
// playerBody : 플레이어 루트 Transform (좌우 회전 + 위치 기준)
// eyeHeight  : 발 기준 눈 높이 — 애니메이션 본 이동을 무시하고 이 값으로 고정
//
// 씬 설정:
//   Player (CharacterController)  ← playerBody 연결
//   CameraHolder  ← 이 스크립트 부착 (계층 구조 어디에 있어도 무관)
//        └─ Main Camera  (Local Position 0,0,0)
public class MouseLook : MonoBehaviour
{
    [Header("References")]
    public Transform playerBody;                // 플레이어 루트 (애니메이션 없는 루트)

    [Header("Settings")]
    public float sensitivity = 0.15f;
    public float verticalClamp = 80f;           // 위아래 최대 각도 (±)
    public bool invertY = false;

    [Header("위치 고정 (애니메이션 본 이동 무시)")]
    public float eyeHeight = 1.6f;              // 발 기준 눈 높이 (m)

    private float _xRotation = 0f;

    public float VerticalAngle => _xRotation;

    void Start()
    {
        // 모든 부모에서 완전히 분리 → 씬 루트 오브젝트가 됨
        // 어떤 애니메이션 본도 이 오브젝트에 영향을 줄 수 없음
        transform.SetParent(null);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        float mouseX = delta.x * sensitivity;
        float mouseY = delta.y * sensitivity * (invertY ? 1f : -1f);

        _xRotation = Mathf.Clamp(_xRotation + mouseY, -verticalClamp, verticalClamp);

        if (playerBody != null)
            playerBody.Rotate(Vector3.up * mouseX);
    }

    void LateUpdate()
    {
        if (playerBody == null) return;

        // 애니메이션이 모두 끝난 뒤 위치·회전을 직접 지정
        // 부모가 없으므로 어떤 본·애니메이션도 이 값을 덮어쓸 수 없음
        transform.position = playerBody.position + Vector3.up * eyeHeight;
        transform.rotation = Quaternion.Euler(_xRotation, playerBody.eulerAngles.y, 0f);
    }

    public void ResetVertical()
    {
        _xRotation = 0f;
    }
}
