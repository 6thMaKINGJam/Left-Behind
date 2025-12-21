# firstMapDesign 브랜치 최신 병합 점검 보고서

## 📋 개요
- **작성일**: 2025-01-XX
- **비교 기준**: `16thMergeTry` (현재 브랜치) vs `origin/firstMapDesign` (최신)
- **목적**: firstMapDesign 브랜치 머지 전 변경사항 점검
- **변경된 파일 수**: 9개 (새 파일 4개, 수정 파일 5개)

---

## 📊 커밋 히스토리

### firstMapDesign에만 있는 최신 커밋들
```
42a7eaa - scene6 + endingscene 완성!;;
26956b7 - Merge remote-tracking branch 'origin/15thMergeTry' into firstMapDesign
61ff25b - 상당히 어설픈 Scene6 + EndingScene;;
2ff0dc6 - Merge remote-tracking branch 'origin/12thMerge' into firstMapDesign
7c1d940 - 혹시몰라수정
```

### 공통 조상
- `16thMergeTry`는 `15thMergeTry`를 기반으로 함
- `firstMapDesign`은 `12thMerge`를 기반으로 하고, 이후 `15thMergeTry`를 머지함

---

## 🔍 변경된 파일 목록

### ✅ 새로 추가된 파일
1. **스크립트 파일**
   - `Assets/Scripts/EndingSequencer.cs` (106줄)
   - `Assets/Scripts/EndingCredit.cs` (54줄)
   - 각각 `.meta` 파일 포함

2. **애니메이션 파일**
   - `Assets/Animation/Player/Player 1.controller`
   - `Assets/Animation/Player/Player 1.controller.meta`

### 📝 수정된 파일
1. **씬 파일**
   - `Assets/Scenes/Scene6.unity` (대폭 수정, 약 1100줄 추가)
   - `Assets/Scenes/EndingScene.unity` (수정, 약 534줄 추가)

2. **프로젝트 설정**
   - `ProjectSettings/EditorBuildSettings.asset` (Scene6, EndingScene 추가)

---

## 📄 새로 추가된 스크립트 분석

### 1. EndingSequencer.cs

**기능**: Scene6에서 엔딩 시퀀스를 관리하는 스크립트

**주요 기능**:
- 게임 UI 비활성화, 엔딩 캔버스 활성화
- 플레이어를 앞으로 이동시키면서 크기 축소 애니메이션
- 엔딩 텍스트 스크롤 (아래에서 위로)
- "앞으로" 버튼 클릭 시 최종 엔딩 루틴 실행
- 최종적으로 `EndingScene`으로 씬 전환

**핵심 코드**:
```csharp
// 엔딩 텍스트 내용
string[] lines = {
    "한때 이곳은 안전했고,", "아무것도 변하지 않아도 괜찮은 장소였다.",
    "너는 그 안정을 떠나기 위해", "스스로를 조금씩 깎아냈다.",
    // ... (총 20줄의 엔딩 텍스트)
    "이제,", "다시 한 번", "선택할 차례다."
};

// EndingScene으로 전환
SceneManager.LoadScene("EndingScene");
```

**주의사항**:
- `SceneManager.LoadScene("EndingScene")` 사용 → 단일 씬 로드 방식
- 현재 `StageManager`는 Additive 방식 사용 → 충돌 가능성 ⚠️

---

### 2. EndingCredit.cs

**기능**: EndingScene에서 크레딧을 표시하는 스크립트

**주요 기능**:
- 크레딧 텍스트 스크롤 (아래에서 위로)
- "[The End]" 표시 후 3초 대기
- 에디터에서는 `EditorApplication.isPlaying = false`
- 빌드에서는 `Application.Quit()`

**크레딧 내용**:
```
7조: Left Behind

기획: 김강희
그래픽: 연정안
개발: 정윤아
개발: 황영서
개발: 조서연

[The End]
```

---

## 🔗 씬 연결 구조 분석

### 현재 구조 (16thMergeTry)
```
IntroScene → Scene1 → Scene2 → Scene3 → Scene4 → Scene5
                                                      ↓
                                              (모든 스테이지 완료)
                                              EndingScene 처리 없음
```

### firstMapDesign 구조
```
IntroScene → Scene1 → Scene2 → Scene3 → Scene4 → Scene5 → Scene6
                                                                  ↓
                                                          EndingSequencer
                                                                  ↓
                                                          EndingScene
                                                                  ↓
                                                          EndingCredit
                                                                  ↓
                                                          게임 종료
```

---

## ⚠️ 잠재적 충돌 및 문제점

### 1. StageManager.cs 충돌 가능성 🔴

**현재 StageManager (16thMergeTry)**:
```csharp
public void LoadNextStage()
{
    currentStageIndex++;
    
    if (currentStageIndex < stageOrder.Count)
    {
        StartCoroutine(ChangeSceneRoutine(stageOrder[currentStageIndex]));
    }
    else
    {
        Debug.Log("[StageManager] 모든 스테이지를 완료했습니다.");
        // EndingScene이 있다면 여기서 처리 가능
    }
}
```

**문제점**:
- `stageOrder`에 `Scene6`가 포함되어 있지 않음
- `EndingScene`으로 가는 로직이 없음
- `EndingSequencer`가 `SceneManager.LoadScene()`을 직접 호출 → Additive 방식과 충돌 가능

**해결 방안**:
1. `stageOrder`에 `Scene6` 추가
2. `LoadNextStage()`에서 `Scene6` 완료 후 `EndingScene`으로 가는 로직 추가
3. 또는 `EndingSequencer`에서 `StageManager`를 통해 씬 전환하도록 수정

---

### 2. 씬 로드 방식 불일치 🔴

**현재 방식 (StageManager)**:
- `SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Additive)`
- PersistentScene 유지
- 씬 언로드 후 새 씬 로드

**firstMapDesign 방식 (EndingSequencer)**:
- `SceneManager.LoadScene("EndingScene")` (단일 씬 로드)
- PersistentScene이 유지되는지 불명확

**영향**:
- EndingScene에서 PersistentScene의 오브젝트들(Player, UI 등)이 남아있을 수 있음
- 또는 EndingScene이 완전히 독립적으로 동작해야 할 수도 있음

---

### 3. PlayerController와의 호환성 🟡

**EndingSequencer에서**:
```csharp
public GameObject player;
// ...
player.transform.position += player.transform.forward * walkSpeed * Time.deltaTime;
player.transform.localScale -= Vector3.one * shrinkSpeed * Time.deltaTime;
```

**주의사항**:
- `PlayerController.Instance`가 DontDestroyOnLoad로 유지되는 경우
- EndingScene에서도 Player가 존재할 수 있음
- EndingCredit에서 게임 종료 시 Player 정리 필요 여부 확인 필요

---

### 4. Build Settings 확인 🟢

**firstMapDesign의 Build Settings**:
- Scene6 추가됨 ✅
- EndingScene 추가됨 ✅
- 순서: PersistentScene → IntroScene → ... → Scene6 → EndingScene

**현재 브랜치 확인 필요**:
- Scene6가 Build Settings에 있는지 확인
- EndingScene이 Build Settings에 있는지 확인

---

## ✅ 머지 전 체크리스트

### 필수 확인 사항

- [ ] **StageManager.cs 수정 필요**
  - [ ] `stageOrder`에 `Scene6` 추가
  - [ ] `LoadNextStage()`에서 `Scene6` 완료 후 `EndingScene` 처리 로직 추가
  - [ ] 또는 `EndingSequencer`에서 `StageManager`를 통해 씬 전환하도록 수정

- [ ] **씬 로드 방식 통일**
  - [ ] `EndingSequencer`의 `SceneManager.LoadScene()` 방식을 Additive로 변경할지 결정
  - [ ] EndingScene에서 PersistentScene 유지 여부 결정

- [ ] **Build Settings 확인** ⚠️ **필수**
  - [ ] Scene6가 Build Settings에 포함되어 있는지 확인 (현재 없음)
  - [ ] EndingScene이 Build Settings에 포함되어 있는지 확인 (현재 없음)
  - [ ] 씬 순서가 올바른지 확인
  - [ ] **현재 상태**: Scene6.unity와 EndingScene.unity 파일은 존재하지만 Build Settings에 없음

- [ ] **PlayerController 호환성**
  - [ ] EndingScene에서 Player가 필요한지 확인
  - [ ] 게임 종료 시 Player 정리 로직 필요 여부 확인

- [ ] **씬 파일 충돌 확인** ⚠️ **주의**
  - [x] Scene6.unity 파일이 현재 브랜치에 있음 (확인됨)
  - [x] EndingScene.unity 파일이 현재 브랜치에 있음 (확인됨)
  - [ ] **충돌 가능성 높음**: Scene6.unity는 약 1133줄의 차이가 있음
  - [ ] 충돌 발생 시 수동 해결 필요

### 선택적 확인 사항

- [ ] **애니메이션 컨트롤러**
  - [ ] `Player 1.controller`가 기존 애니메이션과 충돌하지 않는지 확인

- [ ] **UI 요소**
  - [ ] EndingSequencer의 UI 요소들이 PersistentScene의 UI와 충돌하지 않는지 확인
  - [ ] EndingCredit의 UI가 올바르게 표시되는지 확인

---

## 🔄 머지 전략 제안

### 전략 1: 단계적 머지 (권장)

1. **1단계: 파일 추가**
   - EndingSequencer.cs, EndingCredit.cs 추가
   - Player 1.controller 추가
   - Build Settings에 Scene6, EndingScene 추가

2. **2단계: StageManager 수정**
   - `stageOrder`에 `Scene6` 추가
   - `LoadNextStage()`에서 `Scene6` 완료 후 `EndingScene` 처리 로직 추가

3. **3단계: EndingSequencer 수정**
   - `SceneManager.LoadScene()` 대신 `StageManager`를 통해 씬 전환하도록 수정
   - 또는 Additive 방식으로 변경

4. **4단계: 씬 파일 머지**
   - Scene6.unity 머지
   - EndingScene.unity 머지
   - 충돌 해결

### 전략 2: 직접 머지 후 수정

1. firstMapDesign 브랜치 머지
2. 충돌 발생 시 수동 해결
3. StageManager 수정
4. 테스트

---

## 📝 코드 수정 예시

### StageManager.cs 수정 예시

```csharp
[SerializeField] private List<string> stageOrder = new List<string> { 
    "Scene1", "Scene2", "Scene3", "Scene4", "Scene5", "Scene6" 
};

public void LoadNextStage()
{
    currentStageIndex++;
    
    if (currentStageIndex < stageOrder.Count)
    {
        StartCoroutine(ChangeSceneRoutine(stageOrder[currentStageIndex]));
    }
    else
    {
        Debug.Log("[StageManager] 모든 스테이지를 완료했습니다.");
        // Scene6 완료 후 EndingScene으로 이동
        StartCoroutine(ChangeSceneRoutine("EndingScene"));
    }
}
```

### EndingSequencer.cs 수정 예시

```csharp
// 기존 코드
SceneManager.LoadScene("EndingScene");

// 수정 제안
if (StageManager.Instance != null)
{
    // StageManager를 통해 씬 전환 (Additive 방식 유지)
    StartCoroutine(LoadEndingSceneRoutine());
}
else
{
    // 폴백: 직접 로드
    SceneManager.LoadScene("EndingScene");
}

private IEnumerator LoadEndingSceneRoutine()
{
    // 현재 씬 언로드
    Scene currentScene = SceneManager.GetActiveScene();
    if (currentScene.name != "PersistentScene")
    {
        yield return SceneManager.UnloadSceneAsync(currentScene);
    }
    
    // EndingScene 로드
    yield return SceneManager.LoadSceneAsync("EndingScene", LoadSceneMode.Additive);
    Scene endingScene = SceneManager.GetSceneByName("EndingScene");
    SceneManager.SetActiveScene(endingScene);
}
```

---

## 🎯 최종 권장사항

### ⚠️ 머지 전 필수 작업

1. **Build Settings 업데이트** (최우선)
   - Scene6와 EndingScene을 Build Settings에 추가
   - 씬 순서: ... → Scene5 → Scene6 → EndingScene

2. **StageManager.cs 수정** (필수)
   - `stageOrder`에 `Scene6` 추가
   - `LoadNextStage()`에서 `Scene6` 완료 후 `EndingScene` 처리 로직 추가

3. **씬 파일 충돌 대비**
   - Scene6.unity는 약 1133줄의 차이 → 충돌 가능성 매우 높음
   - Unity 에디터에서 머지 후 수동 해결 필요

4. **EndingSequencer.cs 수정** (권장)
   - 씬 로드 방식을 Additive로 변경하거나 StageManager를 통해 전환
   - 현재는 `SceneManager.LoadScene()` 직접 호출 → PersistentScene과의 호환성 문제 가능

### 📝 머지 순서

1. **1단계**: Build Settings에 Scene6, EndingScene 추가
2. **2단계**: StageManager.cs 수정 (stageOrder에 Scene6 추가)
3. **3단계**: firstMapDesign 브랜치 머지
4. **4단계**: 씬 파일 충돌 해결 (Unity 에디터에서)
5. **5단계**: EndingSequencer.cs 수정 (씬 로드 방식 통일)
6. **6단계**: 테스트 (Scene5 → Scene6 → EndingScene 플로우)

---

## 📌 참고사항

- 기존 분석 문서: `firstMapDesign_vs_11thMerge_차이점_전체정리.md` 참고
- firstMapDesign은 12thMerge 기반, 이후 15thMergeTry를 머지함
- 현재 브랜치(16thMergeTry)는 15thMergeTry 기반
- **공통 조상**: 15thMergeTry (32a304a 커밋)
- Scene6와 EndingScene은 완전히 새로운 기능이므로 기존 스크립트와의 충돌 가능성 낮음
- **주의할 점**: 씬 파일 충돌, 씬 전환 로직, Build Settings 설정

## 🔍 현재 상태 요약

### ✅ 이미 존재하는 파일
- `Assets/Scenes/Scene6.unity` (파일 존재, 내용 다름)
- `Assets/Scenes/EndingScene.unity` (파일 존재, 내용 다름)

### ❌ Build Settings에 없는 씬
- Scene6
- EndingScene

### 📊 변경 통계
- **새 파일**: 4개 (EndingSequencer.cs, EndingCredit.cs, Player 1.controller + meta)
- **수정 파일**: 5개 (Scene6.unity, EndingScene.unity, EditorBuildSettings.asset + meta)
- **Scene6.unity 차이**: 약 1133줄 (충돌 가능성 매우 높음)

