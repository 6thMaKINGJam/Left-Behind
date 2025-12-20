# MiniGamePanel 점검 가이드

MiniGamePanel이 나타나지 않을 때 확인해야 할 항목들

## 1. PersistentScene 점검

### ✅ MinigameUIManager 확인
- **위치**: PersistentScene Hierarchy
- **GameObject 이름**: "MinigameUIManager" (또는 해당 이름)
- **확인 사항**:
  - [ ] MinigameUIManager 스크립트 컴포넌트가 있는지
  - [ ] Inspector에서 "Mini Game UI Panel" 필드에 MiniGamePanel이 할당되어 있는지
  - [ ] "Hit Count Text" 필드에 텍스트 컴포넌트가 할당되어 있는지
  - [ ] "Time Remaining Text" 필드에 텍스트 컴포넌트가 할당되어 있는지

### ✅ MiniGamePanel 확인
- **위치**: PersistentScene Hierarchy (보통 Canvas의 자식)
- **GameObject 이름**: "MiniGamePanel" (또는 MinigameUIManager에서 지정한 이름)
- **확인 사항**:
  - [ ] GameObject가 존재하는지
  - [ ] Inspector에서 "Active" 체크박스 상태 확인 (초기에는 비활성화되어 있어야 함)
  - [ ] Canvas의 자식으로 배치되어 있는지
  - [ ] RectTransform이 올바르게 설정되어 있는지 (화면에 보이도록)

### ✅ Canvas 설정 확인
- **위치**: PersistentScene Hierarchy
- **확인 사항**:
  - [ ] Canvas 컴포넌트가 있는지
  - [ ] Render Mode가 "Screen Space - Overlay" 또는 "Screen Space - Camera"인지
  - [ ] Sort Order가 적절한지 (다른 UI와 겹치지 않도록)
  - [ ] GraphicRaycaster 컴포넌트가 있는지

---

## 2. 각 게임 씬 (Scene1, Scene2, ...) 점검

### ✅ StabilizationDevice 확인
- **위치**: 각 게임 씬 Hierarchy
- **GameObject 이름**: "StabilizationDevice" (또는 프리팹 인스턴스)
- **확인 사항**:
  - [ ] StabilizationDevice 스크립트 컴포넌트가 있는지
  - [ ] Inspector에서 "Auto Find UI Panel"이 ✅ true로 설정되어 있는지
  - [ ] "UI Panel Name"이 "MiniGamePanel"로 설정되어 있는지
  - [ ] Collider2D 컴포넌트가 있고 Is Trigger가 OFF인지

---

## 3. 디버깅 로그 확인

### Console 창에서 확인할 로그:

#### ✅ MinigameUIManager 관련:
- `[StabilizationDevice] MinigameUIManager를 통해 MiniGamePanel을 찾았습니다.`
  → **이 로그가 있으면**: MinigameUIManager는 정상 작동 중 ✅
  → **이 로그가 없으면**: MinigameUIManager.Instance가 null일 수 있음 ❌

#### ✅ 직접 찾기 관련:
- `[StabilizationDevice] 'MiniGamePanel'을 직접 찾았습니다: ...`
  → **이 로그가 있으면**: 직접 찾기 방식으로 동작 중 ✅
  → **이 로그가 없으면**: MiniGamePanel을 찾지 못함 ❌

#### ❌ 경고 로그:
- `[StabilizationDevice] MiniGamePanel을 찾을 수 없습니다.`
  → MinigameUIManager도 없고 MiniGamePanel도 찾지 못함
  → PersistentScene 설정을 다시 확인해야 함

#### ✅ 미니게임 시작 로그:
- `[StabilizationDevice] 연타 미니게임 시작! ...`
  → 미니게임이 시작되었는데 UI가 안 보이면 UI 패널 자체의 문제

---

## 4. 단계별 점검 순서

### Step 1: PersistentScene 확인
1. PersistentScene 열기
2. Hierarchy에서 "MinigameUIManager" 검색
3. 선택 후 Inspector 확인:
   - Mini Game UI Panel 필드에 값이 있는지 확인
   - 없으면 MiniGamePanel GameObject를 드래그해서 할당

### Step 2: MiniGamePanel 확인
1. PersistentScene Hierarchy에서 "MiniGamePanel" 검색
2. 선택 후 Inspector 확인:
   - Active 상태 확인
   - Canvas의 자식인지 확인
   - RectTransform 크기가 0이 아닌지 확인

### Step 3: Play 모드 테스트
1. PersistentScene을 실행
2. Console 창 확인:
   - MinigameUIManager 관련 에러가 없는지 확인
3. 게임 씬 (Scene1 등)으로 이동
4. StabilizationDevice와 상호작용
5. Console 창에서 로그 확인

### Step 4: StabilizationDevice 확인
1. 게임 씬 (예: Scene1) 열기
2. Hierarchy에서 StabilizationDevice 찾기
3. Inspector 확인:
   - Auto Find UI Panel이 true인지
   - UI Panel Name이 올바른지

---

## 5. 일반적인 문제와 해결 방법

### ❌ 문제 1: MiniGamePanel이 보이지 않음
**원인**: 
- Canvas의 Sort Order가 너무 낮아서 다른 UI 뒤에 있음
- MiniGamePanel의 RectTransform 크기가 0
- Active가 false인 상태

**해결**:
- Canvas Sort Order를 높이기 (예: 100)
- MiniGamePanel의 RectTransform Width/Height 확인
- Play 모드에서 미니게임 시작 시 Active 상태 확인

### ❌ 문제 2: MinigameUIManager를 찾을 수 없음
**원인**:
- PersistentScene에 MinigameUIManager가 없음
- MinigameUIManager에 DontDestroyOnLoad가 없어서 씬 전환 시 파괴됨

**해결**:
- PersistentScene에 MinigameUIManager GameObject 생성
- MinigameUIManager 스크립트 컴포넌트 추가
- Inspector에서 MiniGamePanel 연결

### ❌ 문제 3: 버튼 클릭 시 아무 반응 없음
**원인**:
- MinigameUIManager가 MiniGamePanel을 찾지 못함
- StabilizationDevice의 Interact 메서드가 호출되지 않음

**해결**:
- Console 로그 확인
- StabilizationDevice의 Collider2D 설정 확인
- PlayerController의 Interaction Range 확인

---

## 6. 빠른 체크리스트

### PersistentScene:
- [ ] MinigameUIManager GameObject 존재
- [ ] MinigameUIManager 스크립트 컴포넌트 있음
- [ ] Mini Game UI Panel 필드에 MiniGamePanel 할당됨
- [ ] MiniGamePanel GameObject 존재
- [ ] Canvas 존재하고 Sort Order 적절함

### 게임 씬:
- [ ] StabilizationDevice 존재
- [ ] StabilizationDevice 스크립트 컴포넌트 있음
- [ ] Auto Find UI Panel = true
- [ ] Collider2D 설정 올바름

### Play 모드 테스트:
- [ ] Console에 에러 없음
- [ ] "[StabilizationDevice] MinigameUIManager를 통해 MiniGamePanel을 찾았습니다." 로그 있음
- [ ] StabilizationDevice와 상호작용 가능
- [ ] 미니게임 시작 시 MiniGamePanel 활성화됨

