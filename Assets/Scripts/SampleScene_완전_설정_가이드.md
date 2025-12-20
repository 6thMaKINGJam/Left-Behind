# SampleScene 완전 설정 가이드

현재 SampleScene에 필요한 모든 UI 오브젝트와 컴포넌트를 설정하는 가이드입니다.

## 현재 Hierarchy 상태

```
MainCamera
BackGround
NPC
StabilizationDevice
EventSystem
DialogueCanvas
DialogueManager
LossManager
Player
```

## 추가로 필요한 항목들

### 1. CameraShake 컴포넌트 (MainCamera에 추가)

1. **MainCamera 선택**
2. **Add Component** → `CameraShake` 스크립트 추가
3. 완료!

### 2. ScreenGlitchEffect 컴포넌트 (MainCamera에 추가, 선택사항)

1. **MainCamera 선택**
2. **Add Component** → `ScreenGlitchEffect` 스크립트 추가
3. Inspector에서:
   - **Use Screen Shake**: ❌ 체크 해제 (CameraShake와 충돌 방지)
   - **Use Color Shift**: ✅ 체크
   - **Use Noise**: ✅ 체크

### 3. MinigameCanvas 생성

1. Hierarchy 우클릭 → **UI > Canvas**
2. 이름을 **"MinigameCanvas"**로 변경
3. Canvas 컴포넌트:
   - **Sort Order**: 10 (DialogueCanvas보다 위에 표시)

### 4. 미니게임 UI 패널 생성

1. **MinigameCanvas** 우클릭 → **UI > Panel**
2. 이름을 **"MiniGamePanel"**로 변경
3. Rect Transform 설정:
   - **Anchor**: Center
   - **Width**: 400
   - **Height**: 150
   - **Pos X, Pos Y**: 0

4. **MiniGamePanel** 우클릭 → **UI > Text - TextMeshPro** (2개 생성)
   - 첫 번째: 이름 **"HitCountText"**
     - Text: "연타: 0/20"
     - Font Size: 24
     - Alignment: Center
     - Pos Y: 20
   - 두 번째: 이름 **"TimeRemainingText"**
     - Text: "남은 시간: 10.0초"
     - Font Size: 24
     - Alignment: Center
     - Pos Y: -40

5. **MiniGamePanel** 선택 → Inspector에서 **SetActive(false)** (초기 상태: 숨김)

### 5. 미니게임 팝업 패널 생성

1. **MinigameCanvas** 우클릭 → **UI > Panel**
2. 이름을 **"MinigamePopupPanel"**로 변경
3. Rect Transform 설정:
   - **Anchor**: Center
   - **Width**: 500
   - **Height**: 200
   - **Pos X, Pos Y**: 0

4. **MinigamePopupPanel** 우클릭 → **UI > Text - TextMeshPro**
   - 이름: **"PopupMessageText"**
   - Rect Transform: Stretch-Stretch, Left/Right/Top/Bottom: 20
   - Font Size: 22
   - Alignment: Center
   - Text: "메시지"

5. **MinigamePopupPanel** 선택
6. **Add Component** → `MinigamePopup` 스크립트 추가
7. Inspector에서 연결:
   - **Popup Panel**: MinigamePopupPanel
   - **Message Text**: PopupMessageText
   - **Display Duration**: 2
   - **Auto Hide**: ✅ 체크

8. **MinigamePopupPanel** 선택 → Inspector에서 **SetActive(false)** (초기 상태: 숨김)

### 6. 확인 다이얼로그 패널 생성

1. **MinigameCanvas** 우클릭 → **UI > Panel**
2. 이름을 **"ConfirmationDialogPanel"**로 변경
3. Rect Transform 설정:
   - **Anchor**: Center
   - **Width**: 450
   - **Height**: 200
   - **Pos X, Pos Y**: 0

4. **ConfirmationDialogPanel** 우클릭 → **UI > Text - TextMeshPro**
   - 이름: **"ConfirmationMessageText"**
   - Rect Transform: Top-Stretch, Left/Right: 20, Top: 20, Height: 100
   - Font Size: 22
   - Alignment: Center
   - Text: "안정화 장치를 해제할까?"

5. **ConfirmationDialogPanel** 우클릭 → **UI > Button - TextMeshPro** (2개 생성)
   - 첫 번째: 이름 **"YesButton"**
     - Rect Transform: Bottom-Left, Pos X: 50, Pos Y: 30, Width: 150, Height: 50
     - Button의 자식 Text: "예"
   - 두 번째: 이름 **"NoButton"**
     - Rect Transform: Bottom-Right, Pos X: -50, Pos Y: 30, Width: 150, Height: 50
     - Button의 자식 Text: "아니오"

6. **ConfirmationDialogPanel** 선택
7. **Add Component** → `ConfirmationDialog` 스크립트 추가
8. Inspector에서 연결:
   - **Dialog Panel**: ConfirmationDialogPanel
   - **Message Text**: ConfirmationMessageText
   - **Yes Button**: YesButton
   - **No Button**: NoButton

9. **ConfirmationDialogPanel** 선택 → Inspector에서 **SetActive(false)** (초기 상태: 숨김)

### 7. GlitchUI 생성 (선택사항)

1. **MinigameCanvas** 우클릭 → **UI > Panel**
2. 이름을 **"GlitchUIPanel"**로 변경
3. Rect Transform 설정:
   - **Anchor**: Stretch-Stretch
   - **Left, Right, Top, Bottom**: 모두 0 (전체 화면)

4. Image 컴포넌트:
   - **Color**: 검은색 (R:0, G:0, B:0)
   - **Alpha**: 0 (초기에는 투명)

5. **GlitchUIPanel** 선택
6. **Add Component** → `GlitchUI` 스크립트 추가
7. Inspector에서 연결:
   - **Popup Panel**: GlitchUIPanel
   - **Message Text**: (비워둠, 필요 없음)
   - **Display Duration**: 0.5
   - **Auto Hide**: ✅ 체크

8. **GlitchUIPanel** 선택 → Inspector에서 **SetActive(false)** (초기 상태: 숨김)

### 8. DialogueCanvas에 DimmerPanel 추가

1. **DialogueCanvas** 선택
2. DialogueCanvas 우클릭 → **UI > Panel**
3. 이름을 **"DimmerPanel"**로 변경
4. Rect Transform 설정:
   - **Anchor**: Stretch-Stretch
   - **Left, Right, Top, Bottom**: 모두 0 (전체 화면)

5. Image 컴포넌트:
   - **Color**: 검은색 (R:0, G:0, B:0)
   - **Alpha**: 153-200 (원하는 어두움 정도)

6. **DimmerPanel** 선택 → Inspector에서 **SetActive(false)** (초기 상태: 숨김)

7. **DialoguePanel** 선택 (DialogueUI 스크립트가 있는 패널)
8. Inspector에서 **DialogueUI** 컴포넌트 확인
9. **Dimmer Panel** 필드에 **DimmerPanel** 드래그 앤 드롭
10. **Use Dimmer** 체크박스 확인 (기본값: true)

### 9. StabilizationDevice 설정

1. **StabilizationDevice** 오브젝트 선택
2. Inspector에서 **StabilizationDevice** 컴포넌트 확인
3. **UI 설정** 섹션:
   - **Mini Game UI Panel**: MiniGamePanel 드래그 앤 드롭
   - **Hit Count Text**: HitCountText 드래그 앤 드롭
   - **Time Remaining Text**: TimeRemainingText 드래그 앤 드롭

4. **팝업 메시지 설정** 섹션:
   - **Success Message**: "안정화 장치가 깨졌다. 나아가자."
   - **Failure Message**: "안정화 장치 해제에 실패했다. 다시 시도하자."

5. **확인 다이얼로그 설정** 섹션:
   - **Confirmation Message**: "안정화 장치를 해제할까?"

### 10. 맵 경계 오브젝트 생성 (MapBoundary)

1. Hierarchy 우클릭 → **Create Empty**
2. 이름을 **"Boundary_Left"**로 변경
3. **Add Component** → `Box Collider 2D`
4. **Add Component** → `MapBoundary` 스크립트
5. Box Collider 2D 설정:
   - **Is Trigger**: ✅ 체크
   - **Size**: X=1, Y=20 (맵 높이에 맞게 조절)
6. Position 설정: 맵 왼쪽 끝에 배치

7. 위와 동일하게 **Boundary_Right**, **Boundary_Top**, **Boundary_Bottom** 생성
   - 각각 맵의 오른쪽, 위쪽, 아래쪽 끝에 배치

8. 각 MapBoundary 컴포넌트에서:
   - **Auto Calculate Center**: ✅ 체크 (기본값)
   - 또는 **Map Center** 수동 설정: (0, 0, 0)

## 최종 Hierarchy 구조

```
MainCamera (CameraShake, ScreenGlitchEffect)
BackGround
NPC
StabilizationDevice
EventSystem
DialogueCanvas
  ├── DialoguePanel (DialogueUI)
  │   ├── NameText
  │   ├── DialogueText
  │   ├── PortraitImage
  │   └── ContinueIndicator
  └── DimmerPanel
DialogueManager
LossManager
Player
MinigameCanvas
  ├── MiniGamePanel
  │   ├── HitCountText
  │   └── TimeRemainingText
  ├── MinigamePopupPanel (MinigamePopup)
  │   └── PopupMessageText
  ├── ConfirmationDialogPanel (ConfirmationDialog)
  │   ├── ConfirmationMessageText
  │   ├── YesButton
  │   └── NoButton
  └── GlitchUIPanel (GlitchUI) [선택사항]
Boundary_Left (MapBoundary)
Boundary_Right (MapBoundary)
Boundary_Top (MapBoundary)
Boundary_Bottom (MapBoundary)
```

## 체크리스트

### 필수 항목
- [ ] MainCamera에 CameraShake 컴포넌트 추가
- [ ] MinigameCanvas 생성
- [ ] MiniGamePanel 생성 및 StabilizationDevice에 연결
- [ ] MinigamePopupPanel 생성
- [ ] ConfirmationDialogPanel 생성
- [ ] DimmerPanel 생성 및 DialogueUI에 연결
- [ ] MapBoundary 오브젝트 4개 생성 (맵 경계)

### 선택 항목
- [ ] MainCamera에 ScreenGlitchEffect 컴포넌트 추가
- [ ] GlitchUIPanel 생성

## 빠른 설정 순서

1. **CameraShake** → MainCamera에 추가
2. **MinigameCanvas** → 생성
3. **MiniGamePanel** → 생성 및 StabilizationDevice 연결
4. **MinigamePopupPanel** → 생성
5. **ConfirmationDialogPanel** → 생성
6. **DimmerPanel** → DialogueCanvas에 추가 및 DialogueUI 연결
7. **MapBoundary** → 4개 생성 (맵 경계)

## 테스트

1. Play 모드 실행
2. NPC와 대화 → Dimmer 효과 확인
3. StabilizationDevice 상호작용 → 확인 다이얼로그 확인
4. 미니게임 진행 → UI 표시 확인
5. 미니게임 성공/실패 → 팝업 메시지 확인
6. 맵 경계 이탈 → 글리치 효과 및 텔레포트 확인

