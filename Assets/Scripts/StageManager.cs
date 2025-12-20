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
    [SerializeField] private List<string> stageOrder = new List<string> { "Scene1", "Scene2", "Scene3", "Scene4", "Scene5" };
    
    private int currentStageIndex = -1; // -1은 IntroScene, 0부터가 Scene1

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
            Debug.Log("[StageManager] 모든 스테이지를 완료했습니다.");
            // EndingScene이 있다면 여기서 처리 가능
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
        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Additive);
        
        while (!loadOperation.isDone)
        {
            yield return null;
        }

        Scene nextScene = SceneManager.GetSceneByName(nextSceneName);
        if (!nextScene.IsValid())
        {
            Debug.LogError($"[StageManager] {nextSceneName} 씬을 찾을 수 없습니다. Build Settings에 씬이 추가되어 있는지 확인하세요.");
            yield break;
        }

        SceneManager.SetActiveScene(nextScene);
        Debug.Log($"[StageManager] {nextSceneName} 씬으로 전환 완료. (현재 인덱스: {currentStageIndex})");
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
}
