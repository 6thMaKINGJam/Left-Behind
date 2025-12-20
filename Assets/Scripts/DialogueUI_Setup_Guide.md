# 대화 UI 설정 가이드

이 가이드는 Unity에서 쯔꾸르 스타일의 대화 UI를 생성하고 설정하는 방법을 설명합니다.

## 1단계: Canvas 생성

1. Hierarchy 창에서 우클릭
2. **UI > Canvas** 선택
3. Canvas 이름을 "DialogueCanvas"로 변경 (선택사항)

## 2단계: 대화 패널 생성

1. DialogueCanvas를 선택한 상태에서 우클릭
2. **UI > Panel** 선택
3. 이름을 "DialoguePanel"로 변경
4. Rect Transform 설정:
   - Anchor: Bottom-Stretch
   - Pos Y: 50
   - Width: 800-1000 (원하는 크기)
   - Height: 200-250
   - Left/Right: 각각 50-100 (화면 양쪽 여백)

## 3단계: 대화 패널 스타일 설정

1. DialoguePanel 선택
2. Image 컴포넌트 설정:
   - Color: 어두운 색상 (예: 검정색, 반투명)
   - Source Image: 원하는 배경 이미지 (선택사항)

## 4단계: NPC 이름 텍스트 생성

1. DialoguePanel을 선택한 상태에서 우클릭
2. **UI > Text - TextMeshPro** 선택 (처음 사용 시 TMP 임포트 창이 뜨면 Import 클릭)
3. 이름을 "NameText"로 변경
4. Rect Transform 설정:
   - Anchor: Top-Left
   - Pos X: 20
   - Pos Y: -20
   - Width: 200-300
   - Height: 40
5. TextMeshProUGUI 설정:
   - Font Size: 24-28
   - Font Style: Bold
   - Color: 밝은 색상 (예: 흰색, 노란색)
   - Text: "NPC 이름" (임시)

## 5단계: 대화 텍스트 생성

1. DialoguePanel을 선택한 상태에서 우클릭
2. **UI > Text - TextMeshPro** 선택
3. 이름을 "DialogueText"로 변경
4. Rect Transform 설정:
   - Anchor: Stretch-Stretch
   - Left: 20
   - Right: 20
   - Top: -60
   - Bottom: 20
5. TextMeshProUGUI 설정:
   - Font Size: 18-22
   - Color: 흰색
   - Text: "대화 내용이 여기에 표시됩니다..." (임시)
   - Alignment: Top-Left
   - Wrapping: Enabled

## 6단계: NPC 초상화 이미지 생성 (선택사항)

1. DialoguePanel을 선택한 상태에서 우클릭
2. **UI > Image** 선택
3. 이름을 "PortraitImage"로 변경
4. Rect Transform 설정:
   - Anchor: Left-Bottom
   - Pos X: 20
   - Pos Y: 20
   - Width: 100-150
   - Height: 100-150
5. Image 컴포넌트:
   - Source Image: NPC 초상화 스프라이트 (나중에 설정)
   - Preserve Aspect: 체크

## 7단계: 다음 대화 표시 인디케이터 생성 (선택사항)

1. DialoguePanel을 선택한 상태에서 우클릭
2. **UI > Image** 선택
3. 이름을 "ContinueIndicator"로 변경
4. Rect Transform 설정:
   - Anchor: Bottom-Right
   - Pos X: -30
   - Pos Y: 30
   - Width: 20
   - Height: 20
5. Image 컴포넌트:
   - Source Image: 화살표나 깜빡이는 아이콘 (선택사항)
   - Color: 밝은 색상

또는 텍스트로 만들기:
- **UI > Text - TextMeshPro** 선택
- Text: "▶" 또는 "Press E"
- Font Size: 16-20
- Color: 밝은 색상

## 8단계: DialogueUI 스크립트 설정

1. DialoguePanel에 **DialogueUI** 스크립트 추가
2. Inspector에서 다음을 연결:
   - **Dialogue Panel**: DialoguePanel (자기 자신)
   - **Name Text**: NameText
   - **Dialogue Text**: DialogueText
   - **Portrait Image**: PortraitImage (선택사항)
   - **Continue Indicator**: ContinueIndicator (선택사항)
   - **Typing Speed**: 0.05 (원하는 속도로 조절)
   - **Use Typing Effect**: 체크 (타이핑 효과 사용)

## 9단계: DialogueManager 설정

1. 빈 GameObject 생성 (이름: "DialogueManager")
2. **DialogueManager** 스크립트 추가
3. Inspector에서 다음을 연결:
   - **Dialogue UI**: DialoguePanel (DialogueUI 컴포넌트가 있는 오브젝트)
   - **Disable Player Movement During Dialogue**: 체크 (대화 중 플레이어 이동 비활성화)

## 10단계: NPC 설정 업데이트

1. NPC 오브젝트 선택
2. NPC 스크립트의 Inspector에서:
   - **NPC Name**: NPC 이름 설정
   - **Dialogue Lines**: 대화 내용 배열 설정
   - **NPC Portrait**: NPC 초상화 스프라이트 설정 (선택사항)

## 11단계: Canvas 설정 (중요!)

1. DialogueCanvas 선택
2. Canvas 컴포넌트 설정:
   - **Render Mode**: Screen Space - Overlay (기본값)
   - **Sort Order**: 100 (다른 UI 위에 표시되도록)
3. Canvas Scaler 설정:
   - **UI Scale Mode**: Scale With Screen Size
   - **Reference Resolution**: 1920 x 1080 (또는 원하는 해상도)
   - **Match**: 0.5 (가로/세로 균형)

## 추가 커스터마이징

### 배경 이미지 추가
- DialoguePanel의 Image 컴포넌트에 Source Image 할당
- 9-slice 스프라이트 사용 권장 (모서리 둥글게)

### 폰트 변경
- Window > TextMeshPro > Font Asset Creator
- 원하는 폰트로 Font Asset 생성
- NameText와 DialogueText에 적용

### 애니메이션 추가
- DialoguePanel에 Animator 추가
- 나타나기/사라지기 애니메이션 생성
- DialogueUI 스크립트에서 애니메이션 트리거 사용

### 사운드 추가
- DialogueUI 스크립트에 AudioSource 추가
- 타이핑 효과음 재생 로직 추가

## 문제 해결

### UI가 보이지 않음
- Canvas의 Sort Order 확인
- Camera의 Culling Mask 확인
- Canvas의 Render Mode 확인

### 텍스트가 잘림
- DialogueText의 Rect Transform 크기 확인
- TextMeshProUGUI의 Overflow 설정 확인

### 타이핑 효과가 작동하지 않음
- DialogueUI의 Use Typing Effect 체크 확인
- Coroutine이 정상 작동하는지 확인

## 완료!

이제 NPC와 상호작용하면 대화 UI가 표시됩니다. E 또는 Space 키로 대화를 진행할 수 있습니다.

