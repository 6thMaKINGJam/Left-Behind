# firstMapDesign vs 11thMerge 브랜치 차이점 전체 정리

## 📋 개요
- **비교 기준**: `HEAD` (11thMerge, 병합 후) vs `origin/firstMapDesign` (최신)
- **최신 커밋 차이**: firstMapDesign에 `7c1d940 혹시몰라수정` 커밋이 추가로 있음
- **작성일**: 2025-12-21

---

## 📊 커밋 히스토리 차이

### firstMapDesign에만 있는 커밋
- `7c1d940` - 혹시몰라수정 (LossManager.cs, StageManager.cs 수정)

### 11thMerge에만 있는 커밋
- `6305048` - Merge origin/firstMapDesign into 11thMerge
- `4662a2a` - 11th Merge and CameraBound
- `3aad12c` - Merge origin/plz2 (Note 상호작용, CameraBounds 유지)
- `659a8be` - Scene1에서 Note 상호작용 조건으로 StageExit 통과 기능 추가
- 기타 plz2 브랜치 병합 커밋들

---

## 🔍 주요 스크립트 파일 차이점

### 1. **StageManager.cs** 🔴 큰 차이

#### ✅ 11thMerge 버전 특징 (현재 유지)
- **Note 상호작용 기능 유지**
  - `isNoteInteractedInScene1` 변수
  - `SetNoteInteractedInScene1(bool)` 메서드
  - `IsNoteInteractedInScene1()` 메서드
  
- **SceneCameraBounds 기능 유지**
  - `ApplySceneCameraBounds(Scene)` 메서드 (약 50줄)
  - `LoadIntroSceneOnStart()`에서 호출
  - `ChangeSceneRoutine()`에서 호출

- **Scene2부터만 상실 선택**
  ```csharp
  if (currentStageIndex >= 1 && currentStageIndex < stageOrder.Count)
  {
      // Scene2부터 상실 선택 표시
      LossManager.Instance.ShowLossSelection();
  }
  else
  {
      // Scene1은 바로 다음 스테이지로 이동
      LoadNextStage();
  }
  ```

#### ❌ firstMapDesign 버전 특징
- **Note 상호작용 기능 제거**
  - 관련 변수 및 메서드 모두 삭제

- **SceneCameraBounds 기능 제거**
  - `ApplySceneCameraBounds()` 메서드 완전 삭제
  - 카메라 bounds 설정 관련 코드 모두 제거

- **모든 스테이지에서 상실 선택 표시**
  ```csharp
  // Scene1 포함 모든 스테이지에서 상실 선택
  if (LossManager.Instance != null)
  {
      LossManager.Instance.ShowLossSelection();
  }
  ```

- **씬 전환 시 플레이어 이동 제한 해제 추가**
  ```csharp
  yield return new WaitForEndOfFrame();
  if (PlayerController.Instance != null)
  {
      PlayerController.Instance.SetCanMove(true);
      Debug.Log("[StageManager] 새 스테이지 시작: 플레이어 이동 제한 강제 해제 완료");
  }
  ```

---

### 2. **LossManager.cs** 🟡 작은 차이 (최신 커밋 반영 필요)

#### 현재 11thMerge 버전
```csharp
if (!selectedOption.Contains("머무르기") && !selectedOption.Contains("Stay"))
```

#### firstMapDesign 최신 버전 (7c1d940)
```csharp
if (!selectedOption.Contains("머무르기"))
```

**차이점:**
- `!selectedOption.Contains("Stay")` 조건 제거
- 코드 간소화 (한글 옵션만 사용하므로 "Stay" 체크 불필요)

**권장사항:** ✅ 적용 권장 (코드 간소화)

---

### 3. **CameraFollow.cs** 🟡 차이 있음

#### ✅ 11thMerge 버전 (현재 유지)
- `SetBounds()` 메서드 유지
- `GetBounds()` 메서드 유지
- SceneCameraBounds와 연동 가능

#### ❌ firstMapDesign 버전
- `SetBounds()` 메서드 제거
- `GetBounds()` 메서드 제거
- SceneCameraBounds 기능과 독립적으로 동작

---

### 4. **PigController.cs** 🟡 차이 있음

#### ✅ 11thMerge 버전 (현재 유지)
- `chaseSpeed = 5f`
- `duration = 0.5f`
- 코드 포맷팅 표준

#### ❌ firstMapDesign 버전
- `chaseSpeed = 8f` (추격 속도 증가)
- `duration = 1f` (추격 지속 시간 증가)
- 주석 추가 및 코드 포맷팅 변경
- 사용하지 않는 변수 추가 (`playerPos`, `isPlayerNear`, `nextAttackTime`, `direction`)

---

### 5. **StabilizationDevice.cs** 🟡 차이 있음

#### ✅ 11thMerge 버전 (현재 유지)
```csharp
if (currentPlayer != null)
{
    currentPlayer.SetCanMove(true);
}
```

#### ❌ firstMapDesign 버전
```csharp
// PlayerController.Instance 우선 확인
if (PlayerController.Instance != null)
{
    PlayerController.Instance.SetCanMove(true);
}
else if (currentPlayer != null)
{
    currentPlayer.SetCanMove(true);
}
// Time.timeScale = 1f 추가
```

**차이점:**
- 플레이어 이동 재개 로직 개선 (Instance 우선 확인)
- `Time.timeScale = 1f` 명시적 설정 추가

---

### 6. **StageExit.cs** 🔴 큰 차이

#### ✅ 11thMerge 버전 (현재 유지)
- **Scene1 전용 Note 체크 기능**
  - `noteNotInteractedMessage` 필드
  - Scene1인지 확인하는 로직
  - `IsNoteInteractedInScene1()` 체크
  - Note 미상호작용 시 메시지 표시 및 진행 차단

- **Scene1이 아닌 경우 StabilizationDevice 체크**
  - Scene1이 아닐 때만 device 체크
  - Scene1은 Note 체크 우선

#### ❌ firstMapDesign 버전
- **Note 체크 기능 완전 제거**
  - `noteNotInteractedMessage` 필드 제거
  - Scene1 구분 로직 제거
  - Note 상호작용 체크 제거

- **모든 씬에서 StabilizationDevice만 체크**
  - Scene1 구분 없이 항상 device 체크
  - Note 관련 로직 없음

**코드 라인 수 차이:**
- 11thMerge: 약 83줄
- firstMapDesign: 약 44줄 (Note 관련 코드 제거로 약 40줄 감소)

---

### 7. **씬 파일들** 🔴 모두 차이 있음

다음 씬 파일들이 양쪽 모두 수정됨:
- `Scene1.unity`
- `Scene2.unity`
- `Scene3.unity`
- `Scene4.unity` (firstMapDesign에서는 SceneCameraBounds 오브젝트 제거)
- `Scene5.unity`
- `PersistentScene.unity`
- `SampleScene.unity`

**11thMerge 버전 유지** (사용자 요구사항)

---

## 🗑️ firstMapDesign에서 삭제된 파일들

### 스크립트 파일
- ❌ `Assets/Scripts/Note.cs` (11thMerge에는 존재)
- ❌ `Assets/Scripts/SceneCameraBounds.cs` (11thMerge에는 존재)
- ❌ `Assets/Scripts/Editor/FixTextMeshProFont.cs`

### 애니메이션 파일
- ❌ `Assets/Animation/Enemy/mon/` 전체 (Slime 관련)
- ❌ `Assets/Animation/effect/` (light 관련)

### 프리팹 파일
- ❌ `Assets/Prefabs/Slime.prefab`
- ❌ `Assets/Prefabs/monster.prefab`

### 스프라이트 파일
- ❌ `Assets/sprites/Note.png` (11thMerge에는 존재)
- ❌ `Assets/sprites/Glitch (1).jpeg`
- ❌ `Assets/sprites/HPbar.png`
- ❌ `Assets/sprites/Leaves.png`
- ❌ `Assets/sprites/Vine.png`
- ❌ `Assets/sprites/Forest back.jpeg`
- ❌ `Assets/sprites/Mon attack/` 전체
- ❌ `Assets/sprites/Mon idle/` 전체
- ❌ `Assets/sprites/Mon run/` 전체
- ❌ `Assets/sprites/Monster2/` 전체
- ❌ `Assets/sprites/light_scene2/` 전체 (13개 이미지)

### 문서 파일
- ❌ `plz2_병합_점검_보고서.md`
- ❌ `Assets/Scripts/TextMeshPro_설정_가이드_문서.md`

### 기타
- ❌ `.DS_Store` 파일들

**11thMerge에서 모두 유지** (사용자 요구사항)

---

## 📝 파일 상태 요약

| 파일 | 11thMerge 상태 | firstMapDesign 상태 | 병합 전략 |
|------|---------------|---------------------|----------|
| **StageManager.cs** | Note 기능 있음<br>SceneCameraBounds 있음<br>Scene2부터 상실 선택 | Note 기능 없음<br>SceneCameraBounds 없음<br>모든 스테이지 상실 선택 | ✅ 11thMerge 유지 |
| **LossManager.cs** | `&& !selectedOption.Contains("Stay")` 포함 | `Stay` 조건 제거됨 | ⚠️ 최신 커밋 반영 권장 |
| **CameraFollow.cs** | SetBounds/GetBounds 있음 | SetBounds/GetBounds 없음 | ✅ 11thMerge 유지 |
| **PigController.cs** | chaseSpeed=5f, duration=0.5f | chaseSpeed=8f, duration=1f | ✅ 11thMerge 유지 |
| **StabilizationDevice.cs** | currentPlayer만 확인 | Instance 우선 확인, Time.timeScale 설정 | ✅ 11thMerge 유지 |
| **StageExit.cs** | Note 체크 있음<br>Scene1 구분 있음 | Note 체크 없음<br>Scene1 구분 없음 | ✅ 11thMerge 유지 |
| **Note.cs** | 존재함 | 삭제됨 | ✅ 11thMerge 유지 |
| **SceneCameraBounds.cs** | 존재함 | 삭제됨 | ✅ 11thMerge 유지 |
| **씬 파일들** | 모두 수정됨 | 모두 수정됨 | ✅ 11thMerge 유지 |

---

## 🔄 최신 커밋 (7c1d940) 추가 변경사항

### LossManager.cs
```diff
- if (!selectedOption.Contains("머무르기") && !selectedOption.Contains("Stay"))
+ if (!selectedOption.Contains("머무르기"))
```

### StageManager.cs
- 씬 전환 시 플레이어 이동 제한 해제 코드 추가
- Note 상호작용 코드 제거 (이미 제거되어 있었음)
- SceneCameraBounds 코드 제거 (이미 제거되어 있었음)

---

## ✅ 최종 권장사항

### 적용 권장
1. **LossManager.cs**: `Stay` 조건 제거 (코드 간소화)
   - 위험도: 낮음
   - 영향: 코드 가독성 향상
   - 기능: 동일

### 적용 불필요 (11thMerge 유지)
1. **StageManager.cs**: 모든 변경사항 (Note 기능, SceneCameraBounds, 상실 선택 로직)
2. **CameraFollow.cs**: SetBounds/GetBounds 메서드
3. **PigController.cs**: 속도 및 지속 시간 변경
4. **StabilizationDevice.cs**: 플레이어 이동 재개 로직 변경
5. **씬 파일들**: 모두 11thMerge 버전 유지
6. **삭제된 파일들**: 모두 유지

---

## 📌 핵심 차이점 요약

### 게임플레이 로직 차이

| 항목 | 11thMerge | firstMapDesign |
|------|-----------|----------------|
| **상실 선택 시점** | Scene2부터만 | 모든 스테이지 (Scene1 포함) |
| **Note 상호작용** | 지원함 | 지원 안 함 |
| **카메라 경계 제한** | 지원함 | 지원 안 함 |
| **돼지 추격 속도** | 5f | 8f |
| **돼지 추격 지속 시간** | 0.5f | 1f |
| **StageExit Scene1 처리** | Note 체크 | StabilizationDevice만 체크 |

### 코드 구조 차이

| 항목 | 11thMerge | firstMapDesign |
|------|-----------|----------------|
| **Note.cs** | 존재 | 삭제됨 |
| **SceneCameraBounds.cs** | 존재 | 삭제됨 |
| **StageManager.ApplySceneCameraBounds()** | 존재 (50줄) | 삭제됨 |
| **CameraFollow.SetBounds/GetBounds()** | 존재 | 삭제됨 |
| **StageManager 씬 전환 시 플레이어 이동 해제** | 없음 | 있음 |

---

## 🔍 다음 단계

현재 상태에서 firstMapDesign의 최신 커밋(`7c1d940`)을 반영하려면:

1. **LossManager.cs만 선택적으로 수정**
   ```csharp
   // 357번 줄
   - if (!selectedOption.Contains("머무르기") && !selectedOption.Contains("Stay"))
   + if (!selectedOption.Contains("머무르기"))
   ```

2. **StageManager.cs는 수정하지 않음** (11thMerge 버전 유지)

이 변경사항만 적용하면 코드가 더 깔끔해지고, 기능적으로는 동일하게 동작합니다.

