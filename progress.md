# 작업 진행 상황

## 완료된 작업

### 1. MarketUI 시스템 구현
- `MarketUI.cs` 전면 재작성 (레퍼런스 디자인 기반)
  - 아이템 행 클릭으로 선택/해제 토글
  - "모두 선택" + "판매" 버튼
  - 동적 ItemRow 생성 (인벤토리 슬롯 1~3)
  - MarketUI 열릴 때 PlayerInventoryHUD 숨김 처리
- `MarketItemRowUI.cs` 별도 파일로 분리 생성

### 2. ComputerNPC 연결
- Cube 오브젝트에 `ComputerNPC.cs` Add
- E키로 MarketUI 열기/닫기 정상 동작 확인

### 3. HUD MoneyText 수정 (`MoneyUI.cs`)
- 기존: PlayerStats.currentMoney 표시
- 변경: 인벤토리 아이템 총 가치 표시 (흡입 즉시 반영)
- 표시 형식: `소지품 가치\n$0 / $500`
- `InventoryManager.GetTotalInventoryValue()` 메서드 추가

### 4. Canvas UI 구성 (TestScene)
- MarketPanel Canvas 새로 구성 (Sort Order: 10)
- 계층 구조:
  ```
  Canvas
  └─ MarketPanel (Image, MarketUI.cs)
     ├─ LeftPanel (Upgrade/Sell/Close 버튼)
     ├─ MainPanel
     │    ├─ MoneyText
     │    ├─ HeaderRow (이름/가격)
     │    ├─ Divider
     │    ├─ ItemList (VerticalLayoutGroup)
     │    └─ BottomButtons (SelectAll/Sell)
     └─ SummaryPanel (합계/CountText/TotalPriceText)
  ```

### 5. ItemRow 프리팹 구성
- 구조: HighlightBackground + NameText + PriceText + RowDivider
- MarketItemRowUI.cs 연결
- ItemList VerticalLayoutGroup 설정: Spacing 60, Child Alignment Upper Left

### 6. 폰트 설정
- NotoSansKR-Bold 다운로드 및 Font Asset 생성
- Atlas Resolution 4096x4096, Unicode Range AC00-D7A3
- 한글 TMP 오브젝트에 NotoSansKR SDF 적용

---

## 미완료 / 다음 작업

### RowDivider 위치 문제
- NameText, PriceText의 Anchor Y를 **0~1 Stretch**로 설정해야 함
- 현재 텍스트가 ItemRow 하단에 붙어있어 RowDivider가 텍스트 위에 표시됨
- **수정 방법**: NameText, PriceText → Anchor Min Y:0, Max Y:1 로 변경

### 기타 남은 작업 (goal.md 참조)
- [ ] 게임 종료 조건 (GameOverUI) 씬 연결
- [ ] MainStage → Maze1 → MainStage → Maze2 스테이지 흐름 테스트
- [ ] SpecialItemRoom 씬 spawnPoints 연결
- [ ] Build Settings 전체 씬 등록
