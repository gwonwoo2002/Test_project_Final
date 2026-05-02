using UnityEngine;

public class MainMenuBackground : MonoBehaviour
{
    [SerializeField] private float scaleSpeed = 0.3f;  // 속도
    [SerializeField] private float minScale   = 1.0f;  // 최소 배율
    [SerializeField] private float maxScale   = 1.8f;  // 최대 배율

    void Update()
    {
        float scale = minScale + (maxScale - minScale) *
                      (Mathf.Sin(Time.time * scaleSpeed) * 0.5f + 0.5f);
        transform.localScale = Vector3.one * scale;
    }
}
