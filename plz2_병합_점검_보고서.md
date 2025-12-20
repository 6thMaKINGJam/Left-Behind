# plz2 브랜치 병합 전 점검 보고서

## 📋 개요
- **현재 브랜치**: `11thMerge`
- **병합 대상**: `origin/plz2`
- **최신 커밋**: `308ee85` (Revert "Merge remote-tracking branch 'origin/10thMerge' into plz2")
- **주요 작업**: 2씬 라이트 애니메이션 구현

## ⚠️ 주요 충돌 가능성

### 1. **StageManager.cs** 🔴 높은 충돌 가능성
**현재 브랜치 변경사항:**
- Note 상호작용 관련 코드 추가 (`isNoteInteractedInScene1`, `SetNoteInteractedInScene1()`, `IsNoteInteractedInScene1()`)
- `ApplySceneCameraBounds()` 메서드 유지 및 호출

**plz2 브랜치 변경사항:**
- `ApplySceneCameraBounds()` 메서드 완전 제거
- `LoadIntroSceneOnStart()` 및 `ChangeSceneRoutine()`에서 `ApplySceneCameraBounds()` 호출 제거

**충돌 예상:**
- `ApplySceneCameraBounds()` 메서드 전체 (약 50줄)
- `LoadIntroSceneOnStart()` 메서드 끝부분
- `ChangeSceneRoutine()` 메서드 끝부분

**해결 방안:**
- plz2의 변경사항을 따르되, Note 상호작용 관련 코드는 유지
- `ApplySceneCameraBounds()` 관련 코드는 plz2 버전대로 제거

---

### 2. **CameraFollow.cs** 🟡 중간 충돌 가능성
**현재 브랜치:**
- `SetBounds()`, `GetBounds()` 메서드 유지

**plz2 브랜치:**
- `SetBounds()`, `GetBounds()` 메서드 제거

**충돌 예상:**
- 메서드 2개 (약 30줄)

**해결 방안:**
- plz2 버전을 따름 (메서드 제거)
- 단, `StageManager.cs`에서 `ApplySceneCameraBounds()`를 제거하므로 이 메서드들은 더 이상 필요 없음

---

### 3. **SceneCameraBounds.cs** 🟡 중간 충돌 가능성
**현재 브랜치:**
- 파일 존재 및 사용 중

**plz2 브랜치:**
- 파일 삭제됨 (D)

**충돌 예상:**
- 파일 삭제 충돌

**해결 방안:**
- plz2 버전을 따름 (파일 삭제)
- `StageManager.cs`에서 관련 코드가 제거되므로 이 파일도 불필요

---

### 4. **Scene1.unity** 🔴 높은 충돌 가능성
**양쪽 브랜치 모두 수정됨**

**현재 브랜치 변경사항:**
- Note 오브젝트 관련 설정 (추정)

**plz2 브랜치 변경사항:**
- 씬 배치 및 설정 변경

**충돌 예상:**
- Unity 씬 파일은 바이너리 형식이므로 충돌 시 수동 병합 필요

**해결 방안:**
- Unity 에디터에서 수동 병합
- Note 오브젝트 설정 확인 필요

---

### 5. **기타 씬 파일들** 🟢 낮은 충돌 가능성
- `Scene2.unity`, `Scene3.unity`, `Scene4.unity`, `Scene5.unity`
- `PersistentScene.unity`
- 현재 브랜치에서 수정되지 않았으므로 plz2 변경사항 그대로 적용 가능

---

### 6. **새로 추가된 파일들** (충돌 없음)
**plz2에서 추가:**
- `Assets/Animation/effect/` (라이트 애니메이션)
- `Assets/sprites/light_scene2/` (라이트 스프라이트 13개)
- `Assets/sprites/.DS_Store`

**삭제된 파일:**
- `Assets/sprites/Note.png` (Note.png 삭제됨)
- `Assets/sprites/Glitch (1).jpeg` (삭제됨)

**주의사항:**
- `Note.png`가 삭제되었지만, 현재 브랜치에서 `Note.cs` 스크립트를 추가했으므로 스프라이트 재추가 필요할 수 있음

---

## 📝 병합 전 체크리스트

### 필수 작업
- [ ] 현재 작업 중인 변경사항 커밋 또는 스태시
  - `StageManager.cs` (Note 상호작용 기능)
  - `StageExit.cs` (Scene1 조건 변경)
  - `Note.cs` (새 파일)
  - `Scene1.unity` (Note 오브젝트 설정)

### 병합 시 주의사항
1. **StageManager.cs 병합:**
   - ✅ Note 상호작용 관련 코드 유지
   - ❌ `ApplySceneCameraBounds()` 관련 코드 제거 (plz2 버전 따름)

2. **CameraFollow.cs 병합:**
   - ❌ `SetBounds()`, `GetBounds()` 메서드 제거 (plz2 버전 따름)

3. **SceneCameraBounds.cs:**
   - ❌ 파일 삭제 (plz2 버전 따름)

4. **Scene1.unity 병합:**
   - Unity 에디터에서 수동 병합
   - Note 오브젝트 설정 확인

5. **Note.png 스프라이트:**
   - plz2에서 삭제되었으므로 필요 시 재추가

---

## 🔧 권장 병합 순서

1. **현재 변경사항 백업**
   ```bash
   git stash push -m "Note 상호작용 기능 작업 중"
   ```

2. **plz2 브랜치 체크아웃 및 확인**
   ```bash
   git checkout -b plz2-review origin/plz2
   ```

3. **11thMerge로 돌아와서 병합**
   ```bash
   git checkout 11thMerge
   git merge origin/plz2
   ```

4. **충돌 해결**
   - StageManager.cs: Note 코드 유지, ApplySceneCameraBounds 제거
   - CameraFollow.cs: SetBounds/GetBounds 제거
   - SceneCameraBounds.cs: 삭제
   - Scene1.unity: Unity 에디터에서 수동 병합

5. **스태시 복원 및 재적용**
   ```bash
   git stash pop
   ```

6. **테스트**
   - Note 상호작용 기능 동작 확인
   - 씬 전환 동작 확인
   - 라이트 애니메이션 확인

---

## 📊 변경사항 요약

### plz2 브랜치 주요 변경사항
- ✅ Scene2 라이트 애니메이션 구현
- ✅ 카메라 Bounds 시스템 제거 (SceneCameraBounds 삭제)
- ✅ 여러 씬 파일 업데이트
- ✅ 라이트 스프라이트 추가

### 현재 브랜치 주요 변경사항
- ✅ Scene1에서 Note 상호작용 기능 추가
- ✅ StageExit에서 Scene1 조건 변경 (StabilizationDevice → Note)
- ✅ Note.cs 스크립트 추가

---

## ⚡ 빠른 병합 가이드

충돌이 예상되는 파일:
1. `Assets/Scripts/StageManager.cs` - 수동 병합 필요
2. `Assets/Scripts/CameraFollow.cs` - plz2 버전 사용
3. `Assets/Scripts/SceneCameraBounds.cs` - 삭제
4. `Assets/Scenes/Scene1.unity` - Unity 에디터에서 수동 병합

