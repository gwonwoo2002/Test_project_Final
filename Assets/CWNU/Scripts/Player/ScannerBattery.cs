using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Scanner 전용 배터리 싱글톤.
///
/// - Scanner 장착 중 Q키로 손전등 ON/OFF 토글
/// - 손전등 ON  → flashlightDrainRate/s 소모
/// - 아이템 추출 → item.price * extractionCostRatio 소모
/// - 게이지 0    → 손전등 강제 OFF, 추출 불가
/// - ChargeFromValue() → 아이템 가치를 배터리로 교환 충전
///
/// [Inspector 설정]
///   equipmentSystem      : Player의 EquipmentSystem
///   flashlight           : Scanner 앞쪽에 부착한 Light (Point or Spot)
///   maxBattery           : 최대 배터리 (기본 100)
///   flashlightDrainRate  : 손전등 ON 시 초당 소모량 (기본 5)
///   extractionCostRatio  : 아이템 가격 * 이 값 = 추출 소모량 (기본 0.05)
/// </summary>
public class ScannerBattery : MonoBehaviour
{
    public static ScannerBattery Instance { get; private set; }

    [Header("References")]
    public EquipmentSystem equipmentSystem;
    public Light           flashlight;

    [Header("Battery Settings")]
    public float maxBattery           = 100f;
    public float flashlightDrainRate  = 0.55f;  // 초당 소모 (100 / 0.55 ≈ 180초 = 3분)
    public float extractionCostRatio  = 0.05f;  // item.price * ratio = 소모량
    public float minExtractionCost    = 2f;      // 최소 추출 소모량

    [Header("FOV Settings")]
    public float normalFOV = 60f;

    public float CurrentBattery  { get; private set; }
    public float BatteryPercent  => maxBattery > 0f ? CurrentBattery / maxBattery : 0f;
    public bool  IsFlashlightOn  { get; private set; }

    private float  _baseIntensity;
    private Camera _playerCamera;
    private float  _originalFarClip;
    private bool   _originalFog;

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;

        if (equipmentSystem == null)
            equipmentSystem = GetComponent<EquipmentSystem>();

        if (flashlight == null)
            flashlight = GetComponentInChildren<Light>();
    }

    void Start()
    {
        CurrentBattery  = maxBattery;
        _baseIntensity  = flashlight != null ? flashlight.intensity : 1f;
        _playerCamera     = GetComponentInChildren<Camera>();
        if (_playerCamera != null)
        {
            normalFOV        = _playerCamera.fieldOfView;
            _originalFarClip = _playerCamera.farClipPlane;
        }
        _originalFog = RenderSettings.fog;
        ApplyFlashlight(false);
    }

    // ─────────────────────────────────────────────────────────────────────
    void Update()
    {
        bool equipped = equipmentSystem != null && equipmentSystem.IsEquipped;

        // Scanner 해제 시 손전등 강제 OFF
        if (!equipped)
        {
            if (IsFlashlightOn) ApplyFlashlight(false);
            return;
        }

        // Q키 손전등 토글
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame)
            ToggleFlashlight();

        // 손전등 ON → 게이지 소모
        if (IsFlashlightOn)
        {
            CurrentBattery = Mathf.Max(CurrentBattery - flashlightDrainRate * Time.deltaTime, 0f);

            if (CurrentBattery <= 0f)
            {
                ApplyFlashlight(false);
                Debug.Log("[ScannerBattery] 배터리 소진 — 손전등 OFF");
            }
        }

    }

    // ─────────────────────────────────────────────────────────────────────
    /// <summary>Q키 호출 — 배터리 0이면 ON 불가.</summary>
    public void ToggleFlashlight()
    {
        if (!IsFlashlightOn && CurrentBattery <= 0f) return;
        ApplyFlashlight(!IsFlashlightOn);
    }

    void ApplyFlashlight(bool on)
    {
        IsFlashlightOn = on;
        if (flashlight != null)
        {
            flashlight.intensity = on ? _baseIntensity : 0f;
            flashlight.enabled   = on;
        }
        if (_playerCamera != null)
        {
            _playerCamera.farClipPlane = on ? Mathf.Max(1000f, flashlight != null ? flashlight.range * 10f : 1000f) : _originalFarClip;
        }
        Debug.Log($"[ScannerBattery] 손전등 {(on ? "ON" : "OFF")}");
    }

    // ─────────────────────────────────────────────────────────────────────
    /// <summary>
    /// 아이템 추출 시 호출.
    /// 배터리 충분하면 소모 후 true, 부족하면 false (추출 불가).
    /// </summary>
    public bool TryDrainForExtraction(float itemPrice)
    {
        float cost = Mathf.Max(itemPrice * extractionCostRatio, minExtractionCost);
        if (CurrentBattery < cost)
        {
            Debug.Log("[ScannerBattery] 배터리 부족 — 추출 불가");
            return false;
        }
        CurrentBattery -= cost;
        Debug.Log($"[ScannerBattery] 추출 소모: -{cost:F1} → {CurrentBattery:F1}/{maxBattery}");
        return true;
    }

    // ─────────────────────────────────────────────────────────────────────
    /// <summary>아이템 가치를 배터리로 교환 충전 (ScannerBatteryExchanger 호출).</summary>
    public void ChargeFromValue(float itemValue)
    {
        float before = CurrentBattery;
        CurrentBattery = Mathf.Min(CurrentBattery + itemValue, maxBattery);
        Debug.Log($"[ScannerBattery] 충전: +{CurrentBattery - before:F1} → {CurrentBattery:F1}/{maxBattery}");
    }
}
