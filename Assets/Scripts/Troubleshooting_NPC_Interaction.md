# NPC 상호작용 문제 해결 가이드

## 문제: NPC와 상호작용이 안 될 때

### 1. Unity 콘솔 확인
Play 모드에서 NPC에게 접근하고 E/Space를 눌렀을 때 콘솔에 나타나는 메시지를 확인하세요:

- **"상호작용 가능한 오브젝트가 없습니다"** → 아래 2번 확인
- **"[NPC 이름]는 현재 상호작용할 수 없습니다"** → 아래 3번 확인
- **"[NPC 이름]와 상호작용 시작"** → 상호작용은 작동하지만 대화가 안 나옴 → 아래 4번 확인

### 2. PlayerController 설정 확인

#### 2-1. Interactable Layer 설정
1. PlayerController 컴포넌트 선택
2. **Interactable Layer** 확인
   - **비어있거나 "Nothing"으로 되어 있으면** → 모든 레이어 검사 (자동 처리됨)
   - **특정 레이어로 설정하려면** → 아래 Layer 설정 참고

#### 2-2. Interaction Range 확인
- **Interaction Range** 값이 너무 작으면 NPC를 감지하지 못할 수 있습니다
- 기본값: 1 (충분함)
- NPC가 멀리 있으면 값 증가 (예: 2, 3)

#### 2-3. Gizmo로 범위 확인
1. Scene 뷰에서 Player 선택
2. 노란색 원이 보이는지 확인
3. 노란색 원 안에 NPC가 들어와야 함

### 3. NPC 설정 확인

#### 3-1. Collider2D 확인 (필수!)
1. NPC 오브젝트 선택
2. **Collider2D** 컴포넌트가 있는지 확인
   - 없으면: **Component > Physics 2D > Box Collider 2D** 추가
3. **Is Trigger** 체크박스가 **체크되어 있어야 함** ⚠️ 중요!

#### 3-2. NPC 스크립트 확인
1. NPC 컴포넌트의 **Can Interact** 체크박스가 체크되어 있는지 확인
2. **Dialogue Lines** 배열에 대화 내용이 있는지 확인

#### 3-3. Layer 설정 (선택사항)
- PlayerController의 Interactable Layer를 특정 레이어로 설정했다면:
  1. Edit > Project Settings > Tags and Layers
  2. User Layer에 "Interactable" 생성
  3. NPC 오브젝트의 Layer를 "Interactable"로 설정
  4. PlayerController의 Interactable Layer에 "Interactable" 할당

### 4. DialogueManager 확인

#### 4-1. DialogueManager 존재 확인
1. Hierarchy에 "DialogueManager" GameObject가 있는지 확인
2. 없으면: 빈 GameObject 생성 → DialogueManager 스크립트 추가

#### 4-2. DialogueManager 설정 확인
1. DialogueManager 선택
2. **Dialogue UI** 또는 **Dialogue UI Simple** 필드가 할당되어 있는지 확인
3. 할당되지 않았으면 DialoguePanel 할당

### 5. 하이라이트 확인

NPC에게 접근했을 때:
- **NPC가 노란색으로 변하거나 하이라이트되면** → 감지는 되지만 상호작용이 안 되는 것
- **하이라이트가 안 되면** → 감지 자체가 안 되는 것 (Collider 또는 Layer 문제)

### 6. 체크리스트

다음을 모두 확인하세요:

- [ ] NPC에 Collider2D 컴포넌트가 있음
- [ ] Collider2D의 **Is Trigger**가 체크되어 있음
- [ ] NPC에 NPC 스크립트가 추가되어 있음
- [ ] NPC 스크립트의 **Can Interact**가 체크되어 있음
- [ ] NPC 스크립트의 **Dialogue Lines**에 대화 내용이 있음
- [ ] PlayerController의 **Interaction Range**가 충분함 (기본값 1)
- [ ] DialogueManager가 씬에 존재함
- [ ] DialogueManager의 Dialogue UI가 할당되어 있음
- [ ] Play 모드에서 NPC에게 접근했을 때 하이라이트가 됨

### 7. 빠른 테스트

1. **NPC에 BoxCollider2D 추가** (없으면)
2. **Is Trigger 체크**
3. **NPC 스크립트의 Can Interact 체크**
4. **Dialogue Lines에 최소 1개 대화 추가**
5. **PlayerController의 Interaction Range를 3으로 증가** (테스트용)
6. Play 모드 실행
7. NPC에게 접근 (노란색 원 안으로)
8. E 또는 Space 키 누르기

### 8. 여전히 안 되면

Unity 콘솔의 에러 메시지를 확인하고, 다음 정보를 확인하세요:
- 콘솔에 나타나는 모든 메시지
- NPC가 하이라이트되는지 여부
- PlayerController의 Interaction Range 값
- NPC의 Collider2D 설정

