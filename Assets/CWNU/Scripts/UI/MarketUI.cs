using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 시장(Market) 판매 UI  –  레퍼런스 디자인 기반 재구성
///
/// ── Canvas 계층 구조 ─────────────────────────────────────────────────
/// Canvas
/// └─ MarketPanel
///    └─ MainPanel
///         ├─ MoneyText          (우상단 "돈  $3,050")
///         ├─ HeaderRow
///         │    ├─ NameHeader    ("이름")
///         │    └─ PriceHeader   ("가격")
///         ├─ ItemListContainer  (VerticalLayoutGroup – 스크롤 가능)
///         │    └─ [ItemRow 프리팹 동적 생성]
///         └─ BottomButtons
///              ├─ SelectAllButton  ("모두 선택")
///              ├─ SellButton       ("판매")
///              └─ CloseButton      ("닫기")
///
/// ItemRow 프리팹 구성:
///   ├─ ToggleBackground  (Image – 선택 시 하이라이트)
///   ├─ NameText          (TMP)
///   └─ PriceText         (TMP)
/// ─────────────────────────────────────────────────────────────────────
/// </summary>
public class MarketUI : MonoBehaviour
{
    public static MarketUI Instance { get; private set; }

    [Header("루트 패널")]
    public GameObject marketPanel;

    [Header("열릴 때 숨길 HUD")]
    public GameObject inventoryHUD;   // PlayerInventoryHUD 연결

    [Header("닫기")]
    public Button closeButton;

    [Header("상단 – 현재 돈")]
    public TextMeshProUGUI moneyText;   // "돈  3,050"

    [Header("아이템 목록")]
    public Transform        itemListContainer;  // VerticalLayoutGroup
    public GameObject       itemRowPrefab;      // MarketItemRowUI 컴포넌트 포함

    [Header("하단 버튼")]
    public Button selectAllButton;
    public Button sellButton;

    [Header("우하단 합계")]
    public TextMeshProUGUI countText;       // "0 / 3"
    public TextMeshProUGUI totalPriceText;  // "0"

    // ─────────────────────────────────────────────────────────────────────
    private const int FirstSellSlot = InventoryManager.FirstItemSlot; // 1

    private readonly List<MarketItemRowUI> _rows = new();
    private bool _allSelected = false;

    public bool IsOpen { get; private set; }

    // ─────────────────────────────────────────────────────────────────────
    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        marketPanel?.SetActive(false);

        closeButton?.onClick.AddListener(CloseMarket);
        selectAllButton?.onClick.AddListener(OnSelectAllClicked);
        sellButton?.onClick.AddListener(OnSellClicked);
    }

    // ─────────────────────────────────────────────────────────────────────
    public void OpenMarket()
    {
        IsOpen = true;
        marketPanel?.SetActive(true);
        inventoryHUD?.SetActive(false);
        BuildRows();
        RefreshSummary();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible   = true;
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.MarketOpen);
    }

    public void CloseMarket()
    {
        IsOpen = false;
        marketPanel?.SetActive(false);
        inventoryHUD?.SetActive(true);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
        SoundManager.Instance?.PlaySFX(SoundManager.SFXType.UIClick);
    }

    // ─────────────────────────────────────────────────────────────────────
    // 인벤토리 슬롯 1~3 을 읽어 행 생성
    void BuildRows()
    {
        // 기존 행 제거
        foreach (var r in _rows) if (r != null) Destroy(r.gameObject);
        _rows.Clear();
        _allSelected = false;

        if (InventoryManager.Instance == null) return;

        for (int i = 0; i < InventoryManager.SlotCount - FirstSellSlot; i++)
        {
            int slotIdx = FirstSellSlot + i;
            ItemData item = InventoryManager.Instance.GetItem(slotIdx);
            if (item == null) continue;

            GameObject go = Instantiate(itemRowPrefab, itemListContainer);
            MarketItemRowUI row = go.GetComponent<MarketItemRowUI>();
            if (row == null) continue;

            row.Setup(item, slotIdx, OnRowToggled);
            _rows.Add(row);
        }

        RefreshMoneyText();
    }

    // ── 콜백 ─────────────────────────────────────────────────────────────
    void OnRowToggled(MarketItemRowUI _) => RefreshSummary();

    void OnSelectAllClicked()
    {
        _allSelected = !_allSelected;
        foreach (var r in _rows) r.SetSelected(_allSelected);
        RefreshSummary();
    }

    void OnSellClicked()
    {
        if (InventoryManager.Instance == null || PlayerStats.Instance == null) return;

        bool soldAny = false;
        // 선택된 행을 역순으로 처리(리스트 순서 안전)
        for (int i = _rows.Count - 1; i >= 0; i--)
        {
            MarketItemRowUI row = _rows[i];
            if (!row.IsSelected) continue;

            ItemData item = InventoryManager.Instance.GetItem(row.SlotIndex);
            if (item == null) continue;

            InventoryManager.Instance.SellItem(row.SlotIndex);
            PlayerStats.Instance.AddMoney(item.price);
            Debug.Log($"[Market] 판매: {item.itemName}  ${item.price:N0}");
            soldAny = true;
        }

        if (soldAny)
        {
            SoundManager.Instance?.PlaySFX(SoundManager.SFXType.ItemSell);
            BuildRows();      // 목록 재구성
            RefreshSummary();
        }
    }

    // ── UI 갱신 ───────────────────────────────────────────────────────────
    void RefreshMoneyText()
    {
        if (moneyText == null || PlayerStats.Instance == null) return;
        int current = (int)PlayerStats.Instance.currentMoney;
        int goal    = (int)PlayerStats.Instance.goalMoney;
        moneyText.text = $"${current} / ${goal}";
    }

    void RefreshSummary()
    {
        RefreshMoneyText();

        int   selectedCount = 0;
        int   totalCount    = _rows.Count;
        float totalPrice    = 0f;

        foreach (var r in _rows)
        {
            if (!r.IsSelected) continue;
            selectedCount++;
            totalPrice += r.ItemPrice;
        }

        if (countText      != null) countText.text      = $"{selectedCount} / {totalCount}";
        if (totalPriceText != null) totalPriceText.text = $"${totalPrice:N0}";
    }
}

