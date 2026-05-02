using UnityEngine;

/// <summary>
/// 총기 모델을 카메라 시점에 고정하는 비주얼 전용 컴포넌트.
/// 인벤토리 등록 없음 (무기 슬롯 삭제됨).
/// 나중에 별도 무기 인벤토리 시스템 추가 예정.
/// </summary>
public class WeaponHolder : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;
    public Transform playerBody;

    [Header("위치 오프셋")]
    public Vector3 positionOffset = new Vector3(0.15f, -0.15f, 0.35f);

    [Header("수직 움직임")]
    [Range(0f, 1f)]
    public float verticalFollowRatio = 0.3f;
    public float verticalAngleLimit  = 20f;

    [Header("회전 오프셋")]
    public Vector3 rotationOffset = Vector3.zero;

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        float pitch = cameraTransform.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f;
        float limitedPitch = Mathf.Clamp(pitch * verticalFollowRatio, -verticalAngleLimit, verticalAngleLimit);

        float yaw = playerBody != null ? playerBody.eulerAngles.y : cameraTransform.eulerAngles.y;
        Quaternion horizontalRot = Quaternion.Euler(0f, yaw, 0f);

        transform.position = cameraTransform.position + horizontalRot * positionOffset;
        transform.rotation = horizontalRot
                           * Quaternion.Euler(limitedPitch, 0f, 0f)
                           * Quaternion.Euler(rotationOffset);
    }
}
