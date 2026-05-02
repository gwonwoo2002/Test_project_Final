using UnityEngine;

/// <summary>
/// GameStartScene 전용 컨트롤러.
/// 버튼 로직 및 BGM은 MainMenuUI에서 처리.
/// </summary>
public class GameStartSceneController : MonoBehaviour
{
    void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
    }
}
