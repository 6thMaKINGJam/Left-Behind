# firstMapDesign 브랜치 병합 전 점검 보고서

## 📋 개요
- **현재 브랜치**: `11thMerge`
- **병합 대상**: `origin/firstMapDesign`
- **최신 커밋**: `a853db8` (스테이지 넘어가요!ㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜㅜ)
- **주요 작업**: 스테이지 전환 로직 개선, 상실 선택 시스템 개선

## 🔍 주요 변경사항 요약

### 1. **StageManager.cs** 🔴 중요한 변경
**firstMapDesign 변경사항:**
- ✅ **모든 스테이지 종료 시 상실 선택 화면 표시** (Scene1 포함)
  - 기존: Scene2부터만 상실 선택
  - 변경: Scene1 종료 시에도 상실 선택 화면 표시
- ❌ **SceneCameraBounds 관련 코드 완전 제거**
  - `ApplySceneCameraBounds()` 메서드 제거 (약 50줄)
  - `LoadIntroSceneOnStart()`에서 호출 제거
  - `ChangeSceneRoutine()`에서 호출 제거
- ❌ **Note 상호작용 관련 코드 없음** (11thMerge에만 있음)

**11thMerge와의 차이:**
- 11thMerge는 Scene1에서는 상실 선택 없이 바로 다음 스테이지로 이동
- 11thMerge는 SceneCameraBounds 기능 유지 (카메라 경계 제한)
- 11thMerge는 Note 상호작용 기능 포함

---

### 2. **LossManager.cs** 🟡 UI 개선
**firstMapDesign 변경사항:**
- ✅ **상실 선택 옵션 한글화**
  - "Lose Guidance" → "안내 상실"
  - "Lose Sound" → "소리 상실"
  - "Lose Color" → "색감 상실"
  - "Lose Dialogue" → "대화 상실"
  - "Lose Vision" → "시야 상실"
  - "Reduce Speed" → "이동능력 감소"
  - "Stay here" → "아무것도 잃지 않고 머무르기"
- ✅ **"머무르기" 선택 시 다음 스테이지로 이동하지 않음**
  - 기존: 머무르기 선택 후에도 다음 스테이지로 이동
  - 변경: 머무르기 선택 시 스테이지 이동 없이 현재 스테이지 유지
- ✅ **버튼 클릭 리스너 로직 개선**
  - 클로저 이슈 방지를 위한 로컬 변수 복사
  - 기존 리스너 제거 후 새 리스너 추가 (중복 방지)
- ⚠️ **UnityEditor.SceneManagement 네임스페이스 추가** (사용되지 않을 수 있음)

---

### 3. **씬 파일 변경** 🟢 씬 구조 변경
**firstMapDesign에서 수정된 씬:**
- `Scene1.unity` - 수정됨
- `Scene2.unity` - 수정됨
- `Scene3.unity` - 수정됨
- `Scene4.unity` - 수정됨 (SceneCameraBounds 오브젝트 제거)
- `Scene5.unity` - 수정됨
- `PersistentScene.unity` - 수정됨
- `SampleScene.unity` - 수정됨

**11thMerge와의 차이:**
- firstMapDesign의 Scene4.unity에서 SceneCameraBounds 오브젝트가 제거됨
- 11thMerge의 Scene1.unity에는 Note 오브젝트 관련 설정이 있을 가능성

---

### 4. **삭제된 파일들** ⚠️ 주의 필요
**firstMapDesign에서 삭제:**
- ❌ `Assets/Scripts/SceneCameraBounds.cs` 및 `.meta`
- ❌ `Assets/Scripts/Note.cs` 및 `.meta` (11thMerge에는 있음!)
- ❌ `Assets/sprites/Note.png` 및 `.meta`
- ❌ 많은 애니메이션/스프라이트 파일 (Slime 관련, Monster 관련 등)

**주의사항:**
- `Note.cs`가 firstMapDesign에서는 삭제되었지만, 11thMerge에는 중요 기능으로 존재
- 병합 시 Note 관련 코드를 보존해야 함

---

### 5. **PigController.cs** 🟡 변경됨
- 수정되었지만 구체적인 변경사항은 diff 확인 필요

---

### 6. **StabilizationDevice.cs** 🟡 변경됨
- 수정되었지만 구체적인 변경사항은 diff 확인 필요

---

### 7. **StageExit.cs** 🟡 변경됨
- 수정되었지만 구체적인 변경사항은 diff 확인 필요

---

### 8. **PigController.cs** 🟡 변경됨
**firstMapDesign 변경사항:**
- ✅ `chaseSpeed` 5f → 8f로 증가 (돼지 추격 속도 향상)
- ✅ `duration` 0.5f → 1f로 증가 (추격 지속 시간 증가)
- ✅ 코드 포맷팅 및 주석 개선

---

### 9. **StabilizationDevice.cs** 🟡 변경됨
**firstMapDesign 변경사항:**
- ✅ 플레이어 이동 재개 로직 개선
  - `PlayerController.Instance` 우선 확인 후 `currentPlayer` 확인
- ✅ `Time.timeScale = 1f` 추가 (미니게임 종료 시 시간 정규화)

---

## ⚠️ 주요 충돌 가능성

### 1. **StageManager.cs** 🔴 높은 충돌 가능성
**충돌 예상 영역:**
- `ProceedNext()` 메서드 전체
  - firstMapDesign: 모든 스테이지에서 상실 선택 표시
  - 11thMerge: Scene1은 상실 선택 없음
- `ApplySceneCameraBounds()` 메서드
  - firstMapDesign: 제거됨
  - 11thMerge: 유지됨
- `isNoteInteractedInScene1` 관련 코드
  - firstMapDesign: 없음
  - 11thMerge: 있음

**해결 방안:**
- 상실 선택 로직: firstMapDesign 버전 채택 (모든 스테이지에서 상실 선택)
- SceneCameraBounds: firstMapDesign 버전 채택 (제거)
- Note 상호작용: 11thMerge 버전 유지 (현재 브랜치의 기능)

---

### 2. **LossManager.cs** 🟡 중간 충돌 가능성
**충돌 예상 영역:**
- 상실 선택 옵션 텍스트 (한글화)
- `OnSelectionOption()` 메서드의 "머무르기" 처리 로직
- 버튼 리스너 설정 로직

**해결 방안:**
- firstMapDesign 버전 채택 (한글화 및 로직 개선)

---

### 3. **씬 파일들** 🔴 높은 충돌 가능성
**충돌 예상:**
- `Scene1.unity` - 양쪽 모두 수정됨
- `Scene4.unity` - 양쪽 모두 수정됨

**해결 방안:**
- Unity 에디터에서 수동 병합
- Scene1.unity: Note 오브젝트 설정 확인 필요
- Scene4.unity: SceneCameraBounds 오브젝트 제거 확인

---

### 4. **Note.cs** 🔴 파일 존재 충돌
**상황:**
- firstMapDesign: 삭제됨
- 11thMerge: 존재함

**해결 방안:**
- 11thMerge 버전 유지 (현재 브랜치의 기능)

---

## 📝 병합 전 체크리스트

### 필수 작업
- [ ] 현재 작업 중인 변경사항 커밋 또는 스태시
- [ ] firstMapDesign 브랜치 최신 상태 확인 완료
- [ ] 충돌 해결 전략 수립

### 병합 시 주의사항

#### 1. **StageManager.cs 병합 전략:**
```
✅ firstMapDesign 버전 채택:
   - 모든 스테이지 종료 시 상실 선택 표시 (ProceedNext 로직)
   - SceneCameraBounds 관련 코드 제거

✅ 11thMerge 버전 유지:
   - Note 상호작용 관련 코드 (isNoteInteractedInScene1 등)
   - Note 관련 메서드들
```

#### 2. **LossManager.cs 병합 전략:**
```
✅ firstMapDesign 버전 채택:
   - 한글화된 상실 선택 옵션
   - "머무르기" 선택 시 스테이지 이동 안 함
   - 버튼 리스너 로직 개선
```

#### 3. **씬 파일 병합 전략:**
```
✅ Unity 에디터에서 수동 병합:
   - Scene1.unity: Note 오브젝트 확인
   - Scene4.unity: SceneCameraBounds 오브젝트 제거 확인
```

#### 4. **Note.cs 파일:**
```
✅ 11thMerge 버전 유지 (파일 보존)
```

---

## 🔧 권장 병합 순서

1. **현재 변경사항 확인 및 백업**
   ```bash
   git status
   git stash push -m "firstMapDesign 병합 전 백업"
   ```

2. **firstMapDesign 브랜치 체크아웃 및 확인**
   ```bash
   git checkout -b firstMapDesign-review origin/firstMapDesign
   # 변경사항 확인 후
   git checkout 11thMerge
   ```

3. **병합 실행**
   ```bash
   git merge origin/firstMapDesign
   ```

4. **충돌 해결**
   - StageManager.cs: 위의 병합 전략 적용
   - LossManager.cs: firstMapDesign 버전 채택
   - 씬 파일: Unity 에디터에서 수동 병합
   - Note.cs: 11thMerge 버전 유지 (충돌 발생 시)

5. **테스트**
   - 모든 스테이지에서 상실 선택 화면 표시 확인
   - "머무르기" 선택 시 스테이지 이동 안 함 확인
   - Note 상호작용 기능 동작 확인
   - 카메라 경계 제한 기능이 제거되었는지 확인

---

## 📊 변경사항 요약

### firstMapDesign 브랜치 주요 변경사항
- ✅ **모든 스테이지에서 상실 선택 화면 표시** (게임 디자인 변경)
- ✅ **상실 선택 옵션 한글화** (UX 개선)
- ✅ **"머무르기" 선택 시 스테이지 이동 안 함** (버그 수정)
- ✅ **SceneCameraBounds 시스템 제거** (카메라 경계 제한 기능 제거)
- ✅ **버튼 리스너 로직 개선** (중복 방지)
- ✅ **여러 씬 파일 업데이트**

### 11thMerge 브랜치에서 유지해야 할 기능
- ✅ **Note 상호작용 기능** (Scene1에서 Note 상호작용)
- ✅ **Note.cs 스크립트**
- ✅ **Scene1에서 Note 상호작용 완료 상태 관리**

---

## 🎯 머지 받아올 주요 항목

### ✅ **권장 병합 항목:**

1. **LossManager.cs의 한글화 및 로직 개선** ⭐⭐⭐
   - 상실 선택 옵션 한글화
   - "머무르기" 선택 시 스테이지 이동 안 함 (중요 버그 수정)
   - 버튼 리스너 로직 개선

2. **StageManager.cs의 상실 선택 로직** ⭐⭐
   - 모든 스테이지에서 상실 선택 표시 (게임 디자인에 따라 결정 필요)

3. **SceneCameraBounds 제거** ⭐
   - 카메라 경계 제한 기능 제거 (의도적인 변경인지 확인 필요)
   - 만약 기능이 필요하다면 병합하지 않아야 함

### ❓ **확인이 필요한 항목:**

1. **SceneCameraBounds 제거 의도**
   - 게임 디자인상 카메라 경계 제한이 필요 없는가?
   - 만약 필요하다면 firstMapDesign의 변경사항을 받지 않아야 함

2. **모든 스테이지에서 상실 선택 표시**
   - 게임 디자인상 Scene1에서도 상실 선택이 필요한가?
   - 현재 11thMerge는 Scene1에서는 상실 선택 없음

---

## ⚡ 빠른 병합 가이드

### 먼저 확인할 사항:
1. **카메라 경계 제한 기능이 필요한가?**
   - 필요하다면: SceneCameraBounds 관련 코드는 병합하지 않음
   - 필요없다면: firstMapDesign 버전 채택 (제거)

2. **Scene1에서도 상실 선택이 필요한가?**
   - 필요하다면: firstMapDesign 버전 채택
   - 필요없다면: 11thMerge 버전 유지

### 확실히 병합할 항목:
- ✅ LossManager.cs의 한글화 및 "머무르기" 로직 개선

