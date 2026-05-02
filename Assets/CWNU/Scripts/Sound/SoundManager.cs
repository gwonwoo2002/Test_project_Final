using UnityEngine;

/// <summary>
/// 사운드 싱글톤. DontDestroyOnLoad.
/// Inspector에서 각 클립 할당 후 PlaySFX() / PlayBGM() 호출.
///
/// 사용 예)
///   SoundManager.Instance?.PlaySFX(SoundManager.SFXType.ItemPickup);
///   SoundManager.Instance?.PlayBGM(SoundManager.BGMType.Stage);
/// </summary>
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    // ── SFX 타입 ──────────────────────────────────────────────────────────
    public enum SFXType
    {
        ItemPickup,     // 아이템 줍기
        ItemSell,       // 아이템 판매
        ItemDrop,       // 아이템 드롭
        DoorOpen,       // 문 열기
        ScannerBeep,    // 스캐너 탐지음
        ScannerAbsorb,  // 스캐너 흡수 완료
        MonsterDetect,  // 몬스터 발견
        PlayerHit,      // 플레이어 피격
        PlayerDead,     // 플레이어 사망
        QuotaFilled,    // 할당량 달성
        MarketOpen,     // 시장 UI 열기
        UIClick,        // 일반 버튼
        SpecialItem,    // 특별 아이템 획득
    }

    // ── BGM 타입 ──────────────────────────────────────────────────────────
    public enum BGMType { Menu, Stage, GameOver }

    // ─────────────────────────────────────────────────────────────────────
    [Header("SFX 클립 (열거형 순서대로 할당)")]
    public AudioClip[] sfxClips;   // Inspector에서 SFXType 순서대로 드래그

    [Header("BGM 클립")]
    public AudioClip menuBGM;
    public AudioClip stageBGM;
    public AudioClip gameOverBGM;

    [Header("볼륨")]
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float bgmVolume = 0.4f;

    private AudioSource _sfxSource;
    private AudioSource _bgmSource;

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // SFX AudioSource (다중 재생 가능)
        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
        _sfxSource.volume = sfxVolume;

        // BGM AudioSource (루프)
        _bgmSource = gameObject.AddComponent<AudioSource>();
        _bgmSource.playOnAwake = false;
        _bgmSource.loop = true;
        _bgmSource.volume = bgmVolume;
    }

    // ─────────────────────────────────────────────────────────────────────
    public void PlaySFX(SFXType type)
    {
        int idx = (int)type;
        if (sfxClips == null || idx >= sfxClips.Length || sfxClips[idx] == null)
        {
            Debug.LogWarning($"[SoundManager] SFX 클립 없음: {type}");
            return;
        }
        _sfxSource.volume = sfxVolume;
        _sfxSource.PlayOneShot(sfxClips[idx]);
    }

    public void PlaySFXAt(SFXType type, Vector3 worldPos)
    {
        int idx = (int)type;
        if (sfxClips == null || idx >= sfxClips.Length || sfxClips[idx] == null) return;
        AudioSource.PlayClipAtPoint(sfxClips[idx], worldPos, sfxVolume);
    }

    public void PlayBGM(BGMType type)
    {
        AudioClip clip = type switch
        {
            BGMType.Menu     => menuBGM,
            BGMType.Stage    => stageBGM,
            BGMType.GameOver => gameOverBGM,
            _                => null
        };

        if (clip == null) return;
        if (_bgmSource.clip == clip && _bgmSource.isPlaying) return; // 이미 재생 중

        _bgmSource.volume = bgmVolume;
        _bgmSource.clip   = clip;
        _bgmSource.Play();
    }

    public void StopBGM()  => _bgmSource.Stop();
    public void SetSFXVolume(float v)  { sfxVolume = v;  _sfxSource.volume = v; }
    public void SetBGMVolume(float v)  { bgmVolume = v;  _bgmSource.volume = v; }
}
