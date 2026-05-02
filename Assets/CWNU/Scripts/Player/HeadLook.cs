using UnityEngine;

public class HeadLook : MonoBehaviour
{
    [Header("References")]
    public Transform headBone;
    public Transform cameraHolder;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float verticalWeight = 0.6f;

    // 애니메이션 시작 전 head 본의 부모 기준 로컬 회전 저장
    private Quaternion _defaultLocalRotation;

    void Start()
    {
        if (headBone != null)
            _defaultLocalRotation = headBone.localRotation;
    }

    void LateUpdate()
    {
        if (headBone == null || cameraHolder == null) return;

        // 카메라 수직 각도
        float pitch = cameraHolder.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f;

        // 기본 로컬 회전(바인드 포즈) + 수직 회전만 추가
        // 애니메이션 좌우 흔들림은 Y를 기본값으로 고정해 제거
        headBone.localRotation = _defaultLocalRotation *
            Quaternion.Euler(pitch * verticalWeight, 0f, 0f);
    }
}