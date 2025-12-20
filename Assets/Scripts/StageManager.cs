using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    [Header("스테이지 순서(씬 이름 입력)")]
    public List<string> stageOrder = new List<string>();
    private int currentStageIndex = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        } else
        {
            Destroy(gameObject);
        }
    }

    public void ProceedNext()
    {
        string currentSceneName = stageOrder[currentStageIndex];

        if (currentSceneName.Contains("Scene2") || currentSceneName.Contains("Scene3") ||
            currentSceneName.Contains("Scene4") || currentSceneName.Contains("Scene5"))
        {
            LossManager.Instance.ShowLossSelection();
        } else
        {
            LoadNextStage();
        }
    }

    public void LoadNextStage()
    {
        currentStageIndex++;
        if (currentStageIndex < stageOrder.Count)
        {
            StartCoroutine(ChangeSceneRoutin(stageOrder[currentStageIndex]));
        }
    }

    private IEnumerator ChangeSceneRoutin(string nextSceneName)
    {
        if (SceneManager.sceneCount > 1)
        {
            yield return SceneManager.UnloadSceneAsync(SceneManager.GetSceneAt(1));
        }

        yield return SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Additive);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(nextSceneName));
    }

    public int GetCurrentStageNumber()
    {
        return currentStageIndex;
    }
}
