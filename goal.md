# 프로젝트 목표 (Goal)

## 1. 특별 아이템 룸 씬 (최우선과제) ✅ 완료
- `SpecialItemRoom` 씬 생성
- `SpecialItemRoom.cs` : 씬 입장 시 spawnPoints에 특별 아이템 프리팹 스폰, 타이머/아이템 수거 완료 시 MainStage 복귀
- `GameManager.GoToSpecialRoom()` / `StageManager.LoadSpecialRoom()` 으로 씬 전환 연결
- Build Settings에 씬 등록 필요

---

## 2. 게임 종료 조건
- **플레이어 사망** → `PlayerStats.onPlayerDeath` 이벤트 → `GameManager.OnPlayerDied()` → GameOver
- **할당량 달성** → Maze2 씬의 `StageManager`가 매 Update에서 `currentMoney >= stage2Quota` 체크 → `GameManager.TriggerQuotaGameOver()` → GameOver
- GameOver 시 `GameOverUI` 활성화, BGM 전환 (`SoundManager.BGMType.GameOver`)

---

## 3. 시장(Market) 판매 시스템 ✅ 완료 (UI 배치 마무리 필요)
- `MarketUI.cs` 전면 재작성 — 행 클릭 선택/해제, 모두 선택, 판매 버튼
- `MarketItemRowUI.cs` 별도 파일 생성 — 동적 ItemRow 생성
- `InventoryManager.GetTotalInventoryValue()` 추가
- `MoneyUI.cs` 수정 — 인벤토리 총 가치 표시 (`소지품 가치\n$0 / $500`)
- UI 구조:
  ```
  Canvas (Sort Order 10)
  └─ MarketPanel (Image, MarketUI.cs)
     ├─ LeftPanel (Upgrade/Sell/Close 버튼)
     ├─ MainPanel
     │    ├─ MoneyText
     │    ├─ HeaderRow (이름/가격)
     │    ├─ Divider
     │    ├─ ItemList (VerticalLayoutGroup, Spacing 60)
     │    └─ BottomButtons (SelectAll/Sell)
     └─ SummaryPanel (합계/CountText/TotalPriceText)
  ```
- ✅ **완료**: HighlightBackground Pos Y 51 → 0 수정 → 클릭 영역과 텍스트 위치 일치
- ✅ **완료**: MarketUI / MoneyUI 한글 텍스트 → 영문 변경 (Glitcher 폰트 적용 대응)
  - `MoneyUI.cs` : `소지품 가치` → `Item Value`
  - `MarketUI.cs` : `돈` → `Money`
- ✅ **완료**: `TotalPriceText`에 `$` 기호 추가
- ✅ **완료**: `MoneyUI.cs` 이벤트 구독 타이밍 버그 수정 — `OnEnable` 실행 시점에 `InventoryManager.Instance`가 null일 경우 구독 누락 → `Start()`에서 재구독 + `OnEnable()`에 `Refresh()` 추가

---

## 4. 컴퓨터 NPC (판매 Entity) ✅ 완료
- Cube 오브젝트에 `ComputerNPC.cs` Add — E키로 MarketUI 열기/닫기 정상 동작
- 범위 이탈 시 자동으로 MarketUI 닫힘
- MarketUI 열릴 때 PlayerInventoryHUD 자동 숨김 처리

---

## 5. 스테이지 흐름 및 게임오버 조건

```
MainMenu
  └─> MainStage
        ├─> [SpecialItemRoom] (선택)
        └─> Maze1 (1Stage)
              └─> MainStage
                    └─> Maze2 (2Stage)
                          └─> 게임오버 (할당량 달성 or 사망)
```

### 할당량 설정 (`GameManager` Inspector)
| 변수 | 기본값 | 설명 |
|------|--------|------|
| `stage1Quota` | 500 | Maze1 권장 달성 금액 |
| `stage2Quota` | 1000 | Maze2까지 총 목표 금액 (게임오버 조건) |

### 씬 이름 (Build Settings 등록 필수)
| 씬 변수 | 기본 씬 이름 |
|---------|------------|
| `mainMenuScene` | MainMenu |
| `mainStageScene` | MainStage |
| `maze1Scene` | Maze1 |
| `maze2Scene` | Maze2 |
| `specialItemScene` | SpecialItemRoom |

---

## 6. Scanner Battery UI ✅ 완료

- `ScannerBatteryUI.cs` 생성 — HUD Canvas에 상시 표시, RectTransform 너비 방식으로 비율 반영
- 배터리 0~20% 빨강 깜빡임 / 20~50% 노랑 / 50%↑ 초록
- `AbsorberController.AbsorbItem()` — `ScannerBattery.TryDrainForExtraction()` 연결 완료
  - 추출 시 `item.price * extractionCostRatio` 소모 (기본 5%, 최소 2)
  - 배터리 부족 시 추출 차단

### Scene 구조
```
HUD Canvas
  └── BatteryBarRoot  (ScannerBatteryUI.cs)
        ├── BatteryBg   (Image, 진회색)
        └── BatteryFill (Image, Pivot X=0, 오른쪽→왼쪽으로 감소)
```

---

## 7. Scanner Battery 교환기 ✅ 완료

- `ScannerBatteryExchanger.cs` 생성 — 임의 GameObject에 Add
- 범위 진입 → "BatteryExchange / [ 2 / 3 / 4 ] Hold" 텍스트 표시
- Key 2~4 홀드 0.7초 → 해당 슬롯 아이템을 배터리로 교환 (`ChargeFromValue`)
- 범위 내 PlayerDrop 비활성화 (드롭 충돌 방지), 범위 이탈 시 복구

---

## 잔여 작업 체크리스트
- [x] ItemRow — HighlightBackground Pos Y 수정 (클릭 영역 정상화) ✅
- [x] Scanner Battery UI — HUD 상시 표시, 추출/손전등 소모 연동 ✅
- [ ] SpecialItemRoom 씬에 spawnPoints, 아이템 프리팹 실제 연결
- [ ] Maze1 / Maze2 씬에 `StageManager` 컴포넌트 배치 및 `stageType` 설정
- [ ] MainStage 씬에 `ComputerNPC` + `MarketUI` Canvas 배치
- [ ] `GameOverUI` 씬 연결 (사망/할당량 달성 결과 표시)
- [ ] Build Settings에 전체 씬 순서 등록
- [ ] 영문 전용 Glitcher 폰트 — 영문 TMP 오브젝트 전체 적용 마무리
- [ ] MarketUI — LeftPanel 제거, CloseButton → MainPanel 하단 이동 (Unity Inspector 작업)
