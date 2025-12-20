# PlayerController 십자이동 시스템 체크리스트

## ✅ 수정 완료된 코드
- animator null 체크 추가
- obstacleLayer 기본값 처리 개선
- 중복 코드 제거

---

## 🔍 Unity Editor에서 확인해야 할 사항

### 1. Player GameObject 설정

#### Rigidbody2D 컴포넌트 확인
- [ ] Rigidbody2D 컴포넌트가 있는지 확인
- [ ] Gravity Scale = 0
- [ ] Freeze Rotation Z = 체크
- [ ] Body Type = Kinematic (또는 Dynamic)

#### Animator 컴포넌트 확인
- [ ] Animator 컴포넌트가 있는지 확인
- [ ] Controller 필드에 `Assets/Animation/Player/player.controller` 할당되어 있는지 확인
- [ ] Avatar 필드가 None이어도 됨 (Humanoid 사용 안 함)

### 2. Animator Controller 설정 확인

#### Animator Controller 열기
1. `Assets/Animation/Player/player.controller` 더블클릭
2. Animator 창에서 확인:

#### 파라미터 (Parameters) 확인
다음 파라미터들이 있어야 함:
- [ ] **DirX** (Float 타입)
- [ ] **DirY** (Float 타입)  
- [ ] **Walking** (Bool 타입)

#### 애니메이션 상태 확인
다음 애니메이션 클립들이 연결되어 있어야 함:
- [ ] DownWalk.anim
- [ ] LeftWalk.anim
- [ ] RightWalk.anim
- [ ] UpWalk.anim
- [ ] Idle 상태 (선택사항)

### 3. Layer 설정 (장애물 체크용)

#### Obstacle Layer 생성 (선택사항)
장애물을 체크하려면:
1. Edit > Project Settings > Tags and Layers
2. "Obstacle" 레이어 생성 (또는 원하는 이름)
3. 벽/장애물 GameObject에 "Obstacle" 레이어 할당
4. PlayerController의 Inspector에서:
   - Obstacle Layer 필드에 "Obstacle" 레이어 할당

**참고**: Obstacle Layer를 설정하지 않으면 모든 위치가 이동 가능합니다.

### 4. 이동 속도 및 격자 크기 설정

PlayerController Inspector에서:
- [ ] Move Speed: 5 (기본값, 필요시 조절)
- [ ] Grid Size: 1 (한 칸의 크기, 필요시 조절)

---

## 🐛 문제 해결

### 문제 1: 이동이 전혀 안 됨

**확인사항:**
1. Console 창에 에러가 있는지 확인
2. `[PlayerController] Rigidbody2D를 찾을 수 없습니다!` 에러가 있나요?
   → Player GameObject에 Rigidbody2D 컴포넌트 추가 필요

3. `canMove`가 false인지 확인
   - DialogueManager나 다른 스크립트에서 `SetCanMove(false)`를 호출했는지 확인

### 문제 2: 애니메이션이 작동하지 않음

**확인사항:**
1. Console 창에 `[PlayerController] Animator를 찾을 수 없습니다.` 경고가 있나요?
   → Player GameObject에 Animator 컴포넌트 추가 필요

2. Animator Controller가 할당되어 있나요?
   → `player.controller` 파일을 Animator 컴포넌트의 Controller 필드에 할당

3. Animator Controller에 파라미터가 있나요?
   - DirX, DirY, Walking 파라미터 확인

4. 애니메이션 클립들이 연결되어 있나요?
   - DownWalk, LeftWalk, RightWalk, UpWalk 클립 확인

### 문제 3: 이동은 되지만 애니메이션이 바뀌지 않음

**확인사항:**
1. Animator Controller의 트랜지션(Transition) 설정 확인
   - DirX, DirY 값에 따라 적절한 애니메이션으로 전환되는지 확인
   - Walking bool 값에 따라 움직임/정지 상태가 전환되는지 확인

2. 애니메이션 클립의 Loop 설정 확인
   - Loop가 체크되어 있어야 계속 재생됨

### 문제 4: 벽을 통과함

**확인사항:**
1. Obstacle Layer가 설정되어 있나요?
   - PlayerController의 Obstacle Layer 필드 확인
   - 벽/장애물 GameObject에 Obstacle 레이어 할당 확인

2. 벽에 Collider2D가 있나요?
   - 벽 GameObject에 Collider2D 컴포넌트 필요

---

## 🎮 테스트 방법

1. Play 모드 실행
2. 화살표 키 또는 WASD 키 입력
3. Console 창 확인:
   - 에러/경고 메시지 확인
   - `[PlayerController] 이동 불가능한 위치: ...` 로그가 계속 나오는지 확인

4. Player 이동 확인:
   - 플레이어가 격자 단위로 이동하는지 확인
   - 이동 중에는 Walking 애니메이션이 재생되는지 확인

---

## 📝 추가 디버깅

Console 창에서 확인할 수 있는 로그:
- `[PlayerController] Rigidbody2D를 찾을 수 없습니다!` - Rigidbody2D 없음
- `[PlayerController] Animator를 찾을 수 없습니다.` - Animator 없음
- `[PlayerController] 이동 불가능한 위치: ...` - 장애물로 인한 이동 차단

---

## ⚙️ 코드 수정 사항 요약

1. **null 체크 추가**: animator, rb가 null일 경우 처리
2. **obstacleLayer 기본값 처리**: 설정되지 않으면 모든 위치 이동 가능
3. **디버깅 로그 추가**: 문제 진단용
4. **중복 코드 제거**: Start()에서 animator 두 번 가져오던 문제 수정

