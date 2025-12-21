# firstMapDesign 브랜치 머지 전 체크리스트

## ✅ 완료된 작업

### 1. StageManager.cs 수정 완료
- [x] `stageOrder`에 `Scene6` 추가
- [x] `LoadNextStage()`에서 `Scene6` 완료 후 `EndingScene` 처리 로직 추가
- [x] `LoadEndingSceneRoutine()` 메서드 추가 (Single 모드로 로드하여 PersistentScene 언로드)

### 2. Build Settings 확인
- [x] Scene6, EndingScene 추가 완료 (사용자 확인)

### 3. EndingScene 처리 확인
- [x] EndingScene은 Single 모드로 로드되어 PersistentScene 언로드됨
- [x] EndingSequencer의 `SceneManager.LoadScene("EndingScene")`은 Single 모드로 동작
- [x] Player는 PersistentScene에 있으므로 EndingScene에서 자동으로 언로드됨

---

## 📋 머지 시 가져올 파일 목록

### 새로 추가될 파일 (4개)
1. ✅ `Assets/Scripts/EndingSequencer.cs` + `.meta`
2. ✅ `Assets/Scripts/EndingCredit.cs` + `.meta`
3. ✅ `Assets/Animation/Player/Player 1.controller` + `.meta`

### 수정될 파일 (5개)
1. ⚠️ `Assets/Scenes/Scene6.unity` - **충돌 가능성 높음** (약 1133줄 차이)
2. ⚠️ `Assets/Scenes/EndingScene.unity` - 수정됨
3. ✅ `ProjectSettings/EditorBuildSettings.asset` - Scene6, EndingScene 추가

---

## 🔄 머지 전 확인 사항

### EndingSequencer.cs 동작 확인
- `EndingSequencer`는 Scene6에서 실행됨
- `SceneManager.LoadScene("EndingScene")`을 호출하여 Single 모드로 로드
- 이는 PersistentScene을 언로드하므로 사용자 요구사항과 일치 ✅

### StageManager와 EndingSequencer 연동
- **현재 구조**: 
  - StageManager의 `LoadNextStage()`에서 Scene6 완료 후 `LoadEndingSceneRoutine()` 호출
  - 하지만 `EndingSequencer`가 직접 `SceneManager.LoadScene("EndingScene")` 호출
  - **두 경로가 모두 존재함** ⚠️

- **권장 사항**:
  - `EndingSequencer`에서 `StageManager.Instance.LoadEndingScene()` 같은 메서드를 호출하도록 수정
  - 또는 `EndingSequencer`의 `SceneManager.LoadScene()` 호출을 그대로 두고, StageManager의 `LoadEndingSceneRoutine()`은 사용하지 않음
  - **현재는 두 경로 모두 동작하지만, EndingSequencer 경로가 우선됨**

---

## ⚠️ 머지 시 주의사항

### 1. 씬 파일 충돌
- **Scene6.unity**: 약 1133줄의 차이 → **충돌 가능성 매우 높음**
- **해결 방법**: Unity 에디터에서 머지 후 수동으로 해결 필요
- **권장**: firstMapDesign의 Scene6.unity를 그대로 사용 (사용자 요청)

### 2. EndingScene.unity
- 수정됨
- **권장**: firstMapDesign의 EndingScene.unity를 그대로 사용 (사용자 요청)

### 3. EndingSequencer.cs 수정 여부
- 현재 `SceneManager.LoadScene("EndingScene")` 직접 호출
- StageManager의 `LoadEndingSceneRoutine()`과 중복될 수 있음
- **선택 사항**: 
  - 그대로 두기 (현재 동작 유지)
  - StageManager를 통해 전환하도록 수정 (일관성 향상)

---

## 🎯 머지 순서

### 1단계: 머지 실행
```bash
git merge origin/firstMapDesign
```

### 2단계: 충돌 해결
- Scene6.unity 충돌 발생 시 → firstMapDesign 버전 사용
- EndingScene.unity 충돌 발생 시 → firstMapDesign 버전 사용
- Unity 에디터에서 씬 파일 확인 및 수정

### 3단계: (선택) EndingSequencer 수정
- StageManager를 통해 EndingScene으로 가도록 수정할지 결정
- 현재는 그대로 두어도 동작함

### 4단계: 테스트
- Scene5 → Scene6 플로우 테스트
- Scene6 → EndingScene 플로우 테스트
- EndingScene → 크레딧 → 게임 종료 테스트

---

## 📝 추가 확인 사항

### Player 1.controller
- 새로운 애니메이션 컨트롤러
- 기존 Player 애니메이션과 충돌하지 않는지 확인 필요
- 이름이 "Player 1.controller"이므로 기존 컨트롤러와 다른 이름 사용

### EndingSequencer의 Player 참조
- Scene6에서 Player를 참조하여 애니메이션 실행
- EndingScene으로 가면 Player는 언로드됨 (Single 모드)
- **정상 동작** ✅

### EndingCredit
- EndingScene에서 실행됨
- PersistentScene, Player 없이 독립적으로 동작
- **정상 동작** ✅

---

## ✅ 최종 체크리스트

머지 전:
- [x] StageManager.cs 수정 완료
- [x] Build Settings 확인 완료
- [x] EndingScene 처리 로직 확인 완료

머지 시:
- [ ] `git merge origin/firstMapDesign` 실행
- [ ] Scene6.unity 충돌 해결 (firstMapDesign 버전 사용)
- [ ] EndingScene.unity 충돌 해결 (firstMapDesign 버전 사용)
- [ ] (선택) EndingSequencer.cs 수정 검토

머지 후:
- [ ] Unity 에디터에서 씬 파일 확인
- [ ] Scene5 → Scene6 → EndingScene 플로우 테스트
- [ ] 모든 새 파일이 정상적으로 로드되는지 확인

---

## 🔍 참고사항

- **공통 조상**: 15thMergeTry (32a304a)
- **firstMapDesign 최신 커밋**: 42a7eaa (scene6 + endingscene 완성!)
- **현재 브랜치**: 16thMergeTry
- **예상 충돌 파일**: Scene6.unity (약 1133줄 차이)

