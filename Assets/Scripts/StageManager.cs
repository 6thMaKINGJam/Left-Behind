using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    [Header("스테이지 순서(씬 이름 입력)")]
    [SerializeField] private string introSceneName = "IntroScene";
    [SerializeField] private List<string> stageOrder = new List<string> { "Scene1", "Scene2", "Scene3", "Scene4", "Scene5", "Scene6" };
    
    private int currentStageIndex = -1; // -1은 IntroScene, 0부터가 Scene1
    
    // Scene1에서 Note 상호작용 완료 상태
    private bool isNoteInteractedInScene1 = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            // StageOrder 검증
            ValidateStageOrder();
            
            // PersistentScene 시작 시 IntroScene 로드
            StartCoroutine(LoadIntroSceneOnStart());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void ValidateStageOrder()
    {
        if (stageOrder == null)
        {
            Debug.LogError("[StageManager] stageOrder 리스트가 null입니다.");
            return;
        }

        if (stageOrder.Count == 0)
        {
            Debug.LogWarning("[StageManager] stageOrder가 비어있습니다. Inspector에서 스테이지 순서를 설정하세요.");
            return;
        }

        Debug.Log($"[StageManager] StageOrder 검증: 총 {stageOrder.Count}개 스테이지");
        for (int i = 0; i < stageOrder.Count; i++)
        {
            if (string.IsNullOrEmpty(stageOrder[i]))
            {
                Debug.LogError($"[StageManager] StageOrder 인덱스 {i}가 비어있습니다.");
            }
            else
            {
                Debug.Log($"[StageManager] Stage {i + 1}: {stageOrder[i]}");
            }
        }
    }

    private IEnumerator LoadIntroSceneOnStart()
    {
        // IntroScene이 이미 로드되어 있는지 확인
        Scene introScene = SceneManager.GetSceneByName(introSceneName);
        if (!introScene.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(introSceneName, LoadSceneMode.Additive);
            introScene = SceneManager.GetSceneByName(introSceneName);
        }
        SceneManager.SetActiveScene(introScene);
        currentStageIndex = -1; // IntroScene 상태
        
        // IntroScene의 카메라 bounds 설정 적용
        ApplySceneCameraBounds(introScene);
    }

    /// <summary>
    /// IntroScene에서 게임 시작 버튼을 눌렀을 때 호출
    /// Scene1로 이동
    /// </summary>
    public void LoadFirstStage()
    {
        Debug.Log("[StageManager] LoadFirstStage() 호출됨");
        
        if (stageOrder == null || stageOrder.Count == 0)
        {
            Debug.LogError("[StageManager] stageOrder가 비어있습니다.");
            return;
        }

        if (stageOrder[0] == null || string.IsNullOrEmpty(stageOrder[0]))
        {
            Debug.LogError("[StageManager] 첫 번째 스테이지 이름이 비어있습니다.");
            return;
        }

        Debug.Log($"[StageManager] Scene1로 이동 시작: {stageOrder[0]}");
        currentStageIndex = 0;
        StartCoroutine(ChangeSceneRoutine(stageOrder[0]));
    }

    /// <summary>
    /// 현재 스테이지의 출구에서 호출 (StageExitTrigger에서 사용)
    /// 다음 스테이지로 이동
    /// </summary>
    public void ProceedNext()
    {
        Debug.Log($"[StageManager] ProceedNext() 호출됨. 현재 인덱스: {currentStageIndex}");
        
        // IntroScene에서는 LoadFirstStage를 사용해야 함
        if (currentStageIndex < 0)
        {
            Debug.LogWarning("[StageManager] IntroScene에서는 LoadFirstStage()를 사용하세요.");
            return;
        }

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
        // Scene1에서는 바로 다음 스테이지로 이동 (상실 선택 없음)
        // Scene2부터 Scene5까지는 상실 선택 화면 표시
        /*if (currentStageIndex >= 1 && currentStageIndex < stageOrder.Count)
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
        }*/
    }

    /// <summary>
    /// 다음 스테이지로 이동 (상실 선택 후 또는 바로 이동)
    /// </summary>
    public void LoadNextStage()
    {
        currentStageIndex++;
        
        if (currentStageIndex < stageOrder.Count)
        {
            StartCoroutine(ChangeSceneRoutine(stageOrder[currentStageIndex]));
        }
        else
        {
            Debug.Log("[StageManager] 모든 스테이지를 완료했습니다. EndingScene으로 이동합니다.");
            // Scene6 완료 후 EndingScene으로 이동 (Single 모드로 로드하여 PersistentScene 언로드)
            StartCoroutine(LoadEndingSceneRoutine());
        }
    }

    private IEnumerator ChangeSceneRoutine(string nextSceneName)
    {
        Debug.Log($"[StageManager] ChangeSceneRoutine 시작: {nextSceneName}");
        
        // 현재 활성 씬 찾기 (IntroScene 또는 현재 스테이지 씬)
        Scene currentActiveScene = SceneManager.GetActiveScene();
        Debug.Log($"[StageManager] 현재 활성 씬: {currentActiveScene.name}");
        
        // IntroScene이나 다른 스테이지 씬을 언로드 (PersistentScene 제외)
        if (currentActiveScene.name != "PersistentScene" && currentActiveScene.isLoaded)
        {
            Debug.Log($"[StageManager] 현재 씬 언로드 중: {currentActiveScene.name}");
            yield return SceneManager.UnloadSceneAsync(currentActiveScene);
            Debug.Log($"[StageManager] 현재 씬 언로드 완료");
        }

        // 다음 씬이 이미 로드되어 있는지 확인
        Scene existingScene = SceneManager.GetSceneByName(nextSceneName);
        if (existingScene.isLoaded)
        {
            Debug.LogWarning($"[StageManager] {nextSceneName} 씬이 이미 로드되어 있습니다. 언로드 후 재로드합니다.");
            yield return SceneManager.UnloadSceneAsync(existingScene);
        }

        // 다음 씬 로드
        Debug.Log($"[StageManager] 다음 씬 로드 중: {nextSceneName}");
        
        // Build Settings에 씬이 있는지 확인
        bool sceneExistsInBuild = false;
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            if (sceneName == nextSceneName)
            {
                sceneExistsInBuild = true;
                Debug.Log($"[StageManager] {nextSceneName} 씬이 Build Settings에 있습니다. (인덱스: {i})");
                break;
            }
        }
        
        if (!sceneExistsInBuild)
        {
            Debug.LogError($"[StageManager] {nextSceneName} 씬이 Build Settings에 없습니다! File > Build Settings에서 씬을 추가하세요.");
            yield break;
        }
        
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Additive);
        
        if (loadOperation == null)
        {
            Debug.LogError($"[StageManager] {nextSceneName} 씬 로드 작업을 생성할 수 없습니다.");
            yield break;
        }
        
        // 씬 활성화 허용 (기본값이지만 명시적으로 설정)
        loadOperation.allowSceneActivation = true;
        
        Debug.Log($"[StageManager] 씬 로드 시작. 진행률: {loadOperation.progress * 100f:F1}%");
        
        while (!loadOperation.isDone)
        {
            // 진행률 로그 (0.9까지만 표시됨, 활성화되면 1.0이 됨)
            if (loadOperation.progress < 0.9f)
            {
                Debug.Log($"[StageManager] 씬 로드 진행 중... {loadOperation.progress * 100f:F1}%");
            }
            yield return null;
        }

        Debug.Log($"[StageManager] 씬 로드 완료. 씬 찾는 중...");
        
        // 씬이 완전히 로드될 때까지 잠시 대기
        yield return new WaitForSeconds(0.1f);
        
        Scene nextScene = SceneManager.GetSceneByName(nextSceneName);
        if (!nextScene.IsValid() || !nextScene.isLoaded)
        {
            Debug.LogError($"[StageManager] {nextSceneName} 씬을 찾을 수 없거나 로드되지 않았습니다. " +
                         $"isValid: {nextScene.IsValid()}, isLoaded: {(nextScene.IsValid() ? nextScene.isLoaded : false)}");
            
            // 다시 시도
            nextScene = SceneManager.GetSceneByName(nextSceneName);
            if (!nextScene.IsValid())
            {
                Debug.LogError($"[StageManager] 재시도 실패. Build Settings를 확인하세요.");
                yield break;
            }
        }

        Debug.Log($"[StageManager] 씬 찾음: {nextScene.name}, 활성화 중...");
        SceneManager.SetActiveScene(nextScene);
        Debug.Log($"[StageManager] {nextSceneName} 씬으로 전환 완료. (현재 인덱스: {currentStageIndex})");
        
        // 씬의 카메라 bounds 설정 적용
        ApplySceneCameraBounds(nextScene);
        
        // 씬 전환 시 플레이어 이동 제한 해제
        // Scene1은 Scene1IntroSequence가 플레이어 이동을 제어하므로 여기서는 활성화하지 않음
        yield return new WaitForEndOfFrame();
        if (PlayerController.Instance != null)
        {
            // Scene1이 아닌 경우에만 플레이어 이동 활성화
            if (currentStageIndex != 0)
            {
                PlayerController.Instance.SetCanMove(true);
                Debug.Log("[StageManager] 새 스테이지 시작: 플레이어 이동 제한 강제 해제 완료");
            }
            else
            {
                Debug.Log("[StageManager] Scene1 시작: Scene1IntroSequence가 플레이어 이동을 제어합니다.");
            }
        }
    }
    
    /// <summary>
    /// EndingScene을 Single 모드로 로드 (PersistentScene 언로드)
    /// </summary>
    private IEnumerator LoadEndingSceneRoutine()
    {
        Debug.Log("[StageManager] EndingScene 로드 시작 (Single 모드)");
        
        // 현재 활성 씬 언로드 (Scene6)
        Scene currentActiveScene = SceneManager.GetActiveScene();
        if (currentActiveScene.name != "PersistentScene" && currentActiveScene.isLoaded)
        {
            Debug.Log($"[StageManager] 현재 씬 언로드 중: {currentActiveScene.name}");
            yield return SceneManager.UnloadSceneAsync(currentActiveScene);
        }
        
        // PersistentScene도 언로드 (EndingScene에서는 필요 없음)
        Scene persistentScene = SceneManager.GetSceneByName("PersistentScene");
        if (persistentScene.isLoaded)
        {
            Debug.Log("[StageManager] PersistentScene 언로드 중");
            yield return SceneManager.UnloadSceneAsync(persistentScene);
        }
        
        // EndingScene을 Single 모드로 로드 (모든 씬 언로드 후 새로 로드)
        Debug.Log("[StageManager] EndingScene 로드 중 (Single 모드)");
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync("EndingScene", LoadSceneMode.Single);
        
        if (loadOperation == null)
        {
            Debug.LogError("[StageManager] EndingScene 씬 로드 작업을 생성할 수 없습니다.");
            yield break;
        }
        
        loadOperation.allowSceneActivation = true;
        
        while (!loadOperation.isDone)
        {
            yield return null;
        }
        
        Debug.Log("[StageManager] EndingScene 로드 완료");
    }
    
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
        if (mainCamera == null)
        {
            // MainCamera 태그가 없으면 직접 찾기
            mainCamera = FindObjectOfType<Camera>();
        }
        
        if (mainCamera == null)
        {
            Debug.LogWarning("[StageManager] MainCamera를 찾을 수 없습니다.");
            return;
        }
        
        CameraFollow cameraFollow = mainCamera.GetComponent<CameraFollow>();
        if (cameraFollow == null)
        {
            Debug.LogWarning("[StageManager] MainCamera에 CameraFollow 컴포넌트가 없습니다.");
            return;
        }
        
        // SceneCameraBounds가 있으면 적용, 없으면 bounds 비활성화
        if (sceneBounds != null)
        {
            var bounds = sceneBounds.GetBounds();
            cameraFollow.SetBounds(bounds.useBounds, bounds.minX, bounds.maxX, bounds.minY, bounds.maxY);
            Debug.Log($"[StageManager] 씬 '{scene.name}'의 카메라 bounds 적용: useBounds={bounds.useBounds}, " +
                     $"X({bounds.minX}~{bounds.maxX}), Y({bounds.minY}~{bounds.maxY})");
        }
        else
        {
            // SceneCameraBounds가 없으면 bounds 비활성화
            cameraFollow.SetBounds(false, 0f, 0f, 0f, 0f);
            Debug.Log($"[StageManager] 씬 '{scene.name}'에 SceneCameraBounds가 없어 카메라 bounds를 비활성화했습니다.");
        }
    }

    /// <summary>
    /// 현재 스테이지 번호 반환 (Scene1 = 1, Scene2 = 2, ...)
    /// </summary>
    public int GetCurrentStageNumber()
    {
        return currentStageIndex + 1; // 0-based를 1-based로 변환
    }

    /// <summary>
    /// 현재 스테이지 인덱스 반환 (0-based)
    /// </summary>
    public int GetCurrentStageIndex()
    {
        return currentStageIndex;
    }

    /// <summary>
    /// IntroScene인지 확인
    /// </summary>
    public bool IsIntroScene()
    {
        return currentStageIndex < 0;
    }
    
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
}
