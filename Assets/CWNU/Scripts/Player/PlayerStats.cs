using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    [Header("Health")]
    public int maxSegments    = 4;
    public int currentSegments;

    [Header("Stamina")]
    public float maxStamina          = 100f;
    public float currentStamina;
    public float staminaDrainRate    = 25f;
    public float staminaRecoveryRate = 15f;
    public float staminaRecoveryDelay = 2f;

    [Header("Money")]
    public float goalMoney    = 1000f;
    public float currentMoney = 0f;

    [Header("무적 시간")]
    public float invincibleDuration = 3f;
    private float _invincibleTimer = 0f;

    private float _staminaRecoveryTimer = 0f;

    // ── 이벤트 ─────────────────────────────────────────────────────────────
    public UnityEvent onPlayerDeath;

    /// <summary>돈이 변경될 때마다 발생 (현재금액, 목표금액)</summary>
    public event System.Action<float, float> OnMoneyChanged;

    /// <summary>Maze2에서 목표금액 도달 시 발생 (StageManager에서 구독)</summary>
    public event System.Action OnQuotaReached;

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        currentSegments = maxSegments;
        currentStamina  = maxStamina;
    }

    void Update()
    {
        if (_invincibleTimer > 0f)
            _invincibleTimer -= Time.deltaTime;
    }

    // ─────────────────────────────────────────────────────────────────────
    public void TakeHit()
    {
        if (_invincibleTimer > 0f) return;

        currentSegments  = Mathf.Max(currentSegments - 1, 0);
        _invincibleTimer = invincibleDuration;
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.PlayerHit);
        Debug.Log($"[PlayerStats] HP: {currentSegments}/{maxSegments}");
        if (currentSegments <= 0) Die();
    }

    void Die()
    {
        Debug.Log("[PlayerStats] Player Dead");
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.PlayerDead);
        onPlayerDeath?.Invoke();
        gameObject.SetActive(false);
    }

    // ─────────────────────────────────────────────────────────────────────
    public void UpdateStamina(bool isSprinting)
    {
        if (isSprinting && currentStamina > 0f)
        {
            currentStamina          = Mathf.Max(currentStamina - staminaDrainRate * Time.deltaTime, 0f);
            _staminaRecoveryTimer   = 0f;
        }
        else if (!isSprinting)
        {
            _staminaRecoveryTimer += Time.deltaTime;
            if (_staminaRecoveryTimer >= staminaRecoveryDelay)
                currentStamina = Mathf.Min(currentStamina + staminaRecoveryRate * Time.deltaTime, maxStamina);
        }
    }

    public bool CanSprint() => currentStamina > 0f;

    // ─────────────────────────────────────────────────────────────────────
    public void AddMoney(float amount)
    {
        currentMoney += amount;
        Debug.Log($"[PlayerStats] Money: {currentMoney} / {goalMoney}");
        OnMoneyChanged?.Invoke(currentMoney, goalMoney);

        if (currentMoney >= goalMoney)
            OnQuotaReached?.Invoke();
    }

    public void ResetMoney()
    {
        currentMoney = 0f;
        OnMoneyChanged?.Invoke(currentMoney, goalMoney);
    }
}
