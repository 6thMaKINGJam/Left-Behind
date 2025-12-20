# 대화 UI 빠른 시작 가이드

## 방법 1: TextMeshPro 사용 (권장)

### 1. Canvas 생성
- Hierarchy 우클릭 → **UI > Canvas**
- 이름: "DialogueCanvas"

### 2. 대화 패널 생성
- DialogueCanvas 우클릭 → **UI > Panel**
- 이름: "DialoguePanel"
- Rect Transform: Anchor를 Bottom-Stretch로 설정, Height: 200-250

### 3. 텍스트 생성
- DialoguePanel 우클릭 → **UI > Text - TextMeshPro** (2개 생성)
  - "NameText": NPC 이름용 (위쪽, 작은 크기)
  - "DialogueText": 대화 내용용 (아래쪽, 큰 영역)

### 4. 스크립트 연결
- DialoguePanel에 **DialogueUI** 스크립트 추가
- Inspector에서 NameText, DialogueText 연결

### 5. DialogueManager 생성
- 빈 GameObject 생성 → 이름: "DialogueManager"
- **DialogueManager** 스크립트 추가
- Dialogue UI에 DialoguePanel 할당

## 방법 2: 기본 Text 사용 (간단)

### 1-3. 위와 동일하지만
- **UI > Text - TextMeshPro** 대신 **UI > Text** 사용

### 4. 스크립트 연결
- DialoguePanel에 **DialogueUI_Simple** 스크립트 추가
- Inspector에서 NameText, DialogueText 연결

### 5. DialogueManager 설정
- DialogueManager의 **Dialogue UI Simple**에 DialoguePanel 할당

## 최소 설정 (테스트용)

1. Canvas 생성
2. Panel 생성 (이름: DialoguePanel)
3. Text 2개 생성:
   - NameText (위)
   - DialogueText (아래, 넓게)
4. DialoguePanel에 DialogueUI_Simple 추가
5. DialogueManager GameObject 생성 및 스크립트 추가
6. 연결 완료!

## 체크리스트

- [ ] Canvas 생성됨
- [ ] DialoguePanel 생성됨
- [ ] NameText 생성 및 연결됨
- [ ] DialogueText 생성 및 연결됨
- [ ] DialogueUI 또는 DialogueUI_Simple 스크립트 추가됨
- [ ] DialogueManager 생성 및 연결됨
- [ ] NPC에 대화 내용 설정됨

## 테스트

1. Play 모드 실행
2. NPC에게 접근
3. E 또는 Space 키로 상호작용
4. 대화 UI가 나타나는지 확인
5. 다시 E 또는 Space로 대화 진행

## 문제 해결

**UI가 안 보임**
→ Canvas의 Sort Order를 100으로 설정

**텍스트가 안 보임**
→ Text 컴포넌트의 Color가 검은색이 아닌지 확인 (밝은 색으로 변경)

**대화가 진행 안 됨**
→ DialogueManager가 씬에 있는지 확인
→ NPC의 Dialogue Lines가 설정되어 있는지 확인

