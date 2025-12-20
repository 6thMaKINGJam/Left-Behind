# StageManager.cs 현재 상태 vs firstMapDesign 최신 상태 비교

## 📋 개요
- **현재 파일**: `Assets/Scripts/StageManager.cs` (11thMerge)
- **비교 대상**: `origin/firstMapDesign` 최신 버전 (커밋 7c1d940)
- **비교 일시**: 2025-12-21

---

## 🔍 주요 차이점 요약

| 항목 | 현재 (11thMerge) | firstMapDesign | 상태 |
|------|-----------------|----------------|------|
| **Note 상호작용 기능** | ✅ 있음 | ❌ 없음 | **차이 있음** |
| **SceneCameraBounds 기능** | ✅ 있음 | ❌ 없음 | **차이 있음** |
| **상실 선택 로직** | Scene2부터만 | 모든 스테이지 | **차이 있음** |
| **씬 전환 시 플레이어 이동 해제** | ✅ 있음 | ✅ 있음 | **동일** |

---

## 📝 상세 차이점

### 1. **Note 상호작용 관련 코드** 🔴 큰 차이

#### ✅ 현재 (11thMerge) - 유지됨
```csharp
// 17-18번 줄
// Scene1에서 Note 상호작용 완료 상태
private bool isNoteInteractedInScene1 = false;

// 348-363번 줄
/// <summary>
/// Scene1에서 Note 상호작용 완료 상태 설정
/// </summary>
public void SetNoteInteractedInScene1(bool interacted)
{
    isNoteInteractedInScene1 = interacted;
    Debug.Log($"[StageManager] Note 상호작용 상태 설정: {interacted}");
}

/// <summary>
/// Scene1에서 Note 상호작용 완료 여부 확인
/// </summary>
public bool IsNoteInteractedInScene1()
{
    return isNoteInteractedInScene1;
}
```

#### ❌ firstMapDesign - 없음
- 모든 Note 관련 변수 및 메서드 제거됨

---

### 2. **SceneCameraBounds 기능** 🔴 큰 차이

#### ✅ 현재 (11thMerge) - 유지됨

**ApplySceneCameraBounds() 메서드 (272-322번 줄)**
```csharp
/// <summary>
/// 씬에 있는 SceneCameraBounds 컴포넌트를 찾아서 MainCamera의 CameraFollow에 적용합니다.
/// </summary>
private void ApplySceneCameraBounds(Scene scene)
{
    // 씬에서 SceneCameraBounds 컴포넌트 찾기
    SceneCameraBounds sceneBounds = null;
    GameObject[] rootObjects = scene.GetRootGameObjects();
    
    foreach (GameObject rootObj in rootObjects)
    {
        sceneBounds = rootObj.GetComponentInChildren<SceneCameraBounds>();
        if (sceneBounds != null)
        {
            break;
        }
    }
    
    // MainCamera의 CameraFollow 컴포넌트 찾기
    Camera mainCamera = Camera.main;
    // ... (생략)
    
    // SceneCameraBounds가 있으면 적용, 없으면 bounds 비활성화
    if (sceneBounds != null)
    {
        var bounds = sceneBounds.GetBounds();
        cameraFollow.SetBounds(bounds.useBounds, bounds.minX, bounds.maxX, bounds.minY, bounds.maxY);
        Debug.Log($"[StageManager] 씬 '{scene.name}'의 카메라 bounds 적용: ...");
    }
    else
    {
        cameraFollow.SetBounds(false, 0f, 0f, 0f, 0f);
        Debug.Log($"[StageManager] 씬 '{scene.name}'에 SceneCameraBounds가 없어 카메라 bounds를 비활성화했습니다.");
    }
}
```

**호출 위치:**
- `LoadIntroSceneOnStart()` (80번 줄): IntroScene 로드 시
- `ChangeSceneRoutine()` (258번 줄): 씬 전환 완료 시

#### ❌ firstMapDesign - 없음
- `ApplySceneCameraBounds()` 메서드 전체 제거 (약 50줄)
- 모든 호출 제거

---

### 3. **ProceedNext() 메서드** 🔴 큰 차이

#### ✅ 현재 (11thMerge) - Scene2부터만 상실 선택
```csharp
// 123-142번 줄
// Scene1에서는 바로 다음 스테이지로 이동 (상실 선택 없음)
// Scene2부터 Scene5까지는 상실 선택 화면 표시
if (currentStageIndex >= 1 && currentStageIndex < stageOrder.Count)
{
    Debug.Log($"[StageManager] Scene{currentStageIndex + 1}에서 Scene{currentStageIndex + 2}로 이동 - 상실 선택 화면 표시");
    if (LossManager.Instance != null)
    {
        LossManager.Instance.ShowLossSelection();
    }
    else
    {
        Debug.LogWarning("[StageManager] LossManager를 찾을 수 없어 바로 다음 스테이지로 이동합니다.");
        LoadNextStage();
    }
}
else
{
    Debug.Log($"[StageManager] 바로 다음 스테이지로 이동 (현재 인덱스: {currentStageIndex})");
    LoadNextStage();
}
```

**동작:**
- Scene1 (currentStageIndex == 0): 바로 다음 스테이지로 이동
- Scene2~5 (currentStageIndex >= 1): 상실 선택 화면 표시

#### ❌ firstMapDesign - 모든 스테이지에서 상실 선택
```csharp
// 117-126번 줄
if (LossManager.Instance != null)
{
    Debug.Log($"[StageManager] Scene{currentStageIndex + 1} 종료 - 상실 선택 화면 표시");
    LossManager.Instance.ShowLossSelection();
}
else
{
    Debug.LogWarning("[StageManager] LossManager를 찾을 수 없어 바로 다음 스테이지로 이동합니다.");
    LoadNextStage();
}
// 기존 코드는 주석 처리됨
```

**동작:**
- 모든 스테이지 (Scene1 포함): 상실 선택 화면 표시

---

### 4. **ChangeSceneRoutine() 메서드** 🟡 부분 차이

#### ✅ 현재 (11thMerge)
```csharp
// 257-266번 줄
// 씬의 카메라 bounds 설정 적용
ApplySceneCameraBounds(nextScene);

// 씬 전환 시 플레이어 이동 제한 해제
yield return new WaitForEndOfFrame();
if (PlayerController.Instance != null)
{
    PlayerController.Instance.SetCanMove(true);
    Debug.Log("[StageManager] 새 스테이지 시작: 플레이어 이동 제한 강제 해제 완료");
}
```

**포함:**
- ✅ `ApplySceneCameraBounds(nextScene)` 호출
- ✅ 플레이어 이동 제한 해제 코드

#### ❌ firstMapDesign
```csharp
// 262-267번 줄
yield return new WaitForEndOfFrame();
if (PlayerController.Instance != null)
{
    PlayerController.Instance.SetCanMove(true);
    Debug.Log("[StageManager] 새 스테이지 시작: 플레이어 이동 제한 강제 해제 완료");
}
```

**포함:**
- ❌ `ApplySceneCameraBounds()` 호출 없음
- ✅ 플레이어 이동 제한 해제 코드 (동일)

---

### 5. **LoadIntroSceneOnStart() 메서드** 🟡 작은 차이

#### ✅ 현재 (11thMerge)
```csharp
// 79-80번 줄
// IntroScene의 카메라 bounds 설정 적용
ApplySceneCameraBounds(introScene);
```

#### ❌ firstMapDesign
- `ApplySceneCameraBounds()` 호출 제거

---

## 📊 파일 크기 비교

| 파일 | 라인 수 | 상태 |
|------|---------|------|
| **현재 (11thMerge)** | 365줄 | Note + SceneCameraBounds 포함 |
| **firstMapDesign** | 294줄 | Note + SceneCameraBounds 제외 |

**차이:** 약 71줄 (Note 관련 ~20줄 + SceneCameraBounds 관련 ~50줄)

---

## ✅ 공통점 (동일한 부분)

### 1. **씬 전환 시 플레이어 이동 제한 해제**
```csharp
// 둘 다 동일
yield return new WaitForEndOfFrame();
if (PlayerController.Instance != null)
{
    PlayerController.Instance.SetCanMove(true);
    Debug.Log("[StageManager] 새 스테이지 시작: 플레이어 이동 제한 강제 해제 완료");
}
```

### 2. **기본 구조**
- StageManager 기본 구조 동일
- 씬 로드 로직 동일
- 스테이지 인덱스 관리 동일

---

## 🎯 현재 상태 요약

### ✅ 유지 중인 기능 (11thMerge)
1. **Note 상호작용 기능** (완전 유지)
   - `isNoteInteractedInScene1` 변수
   - `SetNoteInteractedInScene1()` 메서드
   - `IsNoteInteractedInScene1()` 메서드

2. **SceneCameraBounds 기능** (완전 유지)
   - `ApplySceneCameraBounds()` 메서드 (전체)
   - `LoadIntroSceneOnStart()`에서 호출
   - `ChangeSceneRoutine()`에서 호출

3. **Scene2부터 상실 선택 로직** (유지)
   - `ProceedNext()`에서 조건부 체크
   - Scene1은 상실 선택 없이 바로 이동

4. **씬 전환 시 플레이어 이동 제한 해제** (firstMapDesign과 동일)
   - `ChangeSceneRoutine()`에 포함

---

## 📌 결론

현재 StageManager.cs는 **요청하신 병합 기준에 따라 올바르게 설정**되어 있습니다:

✅ **유지됨:**
- Note 상호작용 기능
- SceneCameraBounds 기능
- Scene2부터 상실 선택
- 씬 전환 시 플레이어 이동 제한 해제 (firstMapDesign에서 추가된 기능)

❌ **firstMapDesign과 다른 부분 (의도된 차이):**
- Note 상호작용 기능 (firstMapDesign에는 없음)
- SceneCameraBounds 기능 (firstMapDesign에는 없음)
- Scene2부터 상실 선택 (firstMapDesign은 모든 스테이지)

이는 **사용자가 요청한 병합 전략과 일치**합니다.

