using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// MainMenu 씬 전용 시작화면 UI.
///
/// 필요한 오브젝트:
///   Canvas > MainMenuPanel
///     - titleText (TextMeshProUGUI) : 게임 타이틀
///     - startButton (Button)        : 게임 시작
///     - quitButton (Button)         : 종료
///     - [선택] versionText          : 버전 표시
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [Header("UI 연결")]
    public GameObject mainMenuPanel;
    public TextMeshProUGUI titleText;
    public Button startButton;
    public Button quitButton;
    public TextMeshProUGUI versionText;

    [Header("버전")]
    [SerializeField] private string versionString = "v0.1";

    void Start()
    {
        if (versionText != null) versionText.text = versionString;

        startButton?.onClick.AddListener(OnStartClicked);
        quitButton?.onClick.AddListener(OnQuitClicked);

        // 커서 표시
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;

        SoundManager.Instance?.PlayBGM(SoundManager.BGMType.Menu);
    }

    void OnStartClicked()
    {
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.UIClick);
        SoundManager.Instance?.StopBGM();

        if (GameManager.Instance == null)
        {
            // GameManager가 씬에 없을 경우 직접 씬 로드 (개발용)
            UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
            return;
        }
        GameManager.Instance.StartNewGame();
    }

    void OnQuitClicked()
    {
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.UIClick);
        SoundManager.Instance?.StopBGM();
        Debug.Log("[MainMenu] 게임 종료");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
