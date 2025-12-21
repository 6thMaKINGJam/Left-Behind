using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; 

public class SceneObjectController : MonoBehaviour
{[Header("활성화 설정")]
    public string targetSceneName = "Scene5"; // 캔버스가 보여야 할 씬 이름
    public string targetSceneName2 = "3"; 
    public GameObject targetObject;           // 활성화/비활성화할 대상 (Scene5Canvas)
    public GameObject targetObject2; 

    private void Awake()
    {
        // 씬 로드 이벤트 등록
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        // 이벤트 해제
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (targetObject == null) return;
        if (targetObject2 == null) return; 

        // 현재 씬 이름이 목표 이름과 같으면 true, 아니면 false
        bool isTargetScene = (scene.name == targetSceneName);
        targetObject.SetActive(isTargetScene);

        bool isTargetScene2 = (scene.name == targetSceneName2); 
        targetObject2.SetActive(isTargetScene2); 
    }
}