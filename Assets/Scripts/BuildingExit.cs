using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 건물 내부에서 외부로 나가는 출구
/// </summary>
public class BuildingExit : Interactable
{
    [Header("출구 설정")]
    [SerializeField] private string exteriorSceneName = "SampleScene"; // 외부 씬 이름 (기본 씬)
    [SerializeField] private bool useFadeTransition = true;
    [SerializeField] private float transitionDuration = 1f;
    
    private bool isTransitioning = false;
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        if (isTransitioning)
        {
            Debug.LogWarning("[BuildingExit] 이미 씬 전환 중입니다.");
            return;
        }
        
        ExitBuilding();
    }
    
    private void ExitBuilding()
    {
        if (isTransitioning) return;
        
        if (string.IsNullOrEmpty(exteriorSceneName))
        {
            Debug.LogError("[BuildingExit] 외부 씬 이름이 설정되지 않았습니다!");
            return;
        }
        
        // 씬이 존재하는지 확인
        if (!SceneExists(exteriorSceneName))
        {
            Debug.LogError($"[BuildingExit] '{exteriorSceneName}' 씬을 찾을 수 없습니다!");
            return;
        }
        
        isTransitioning = true;
        
        Debug.Log("[BuildingExit] 건물에서 나갑니다...");
        
        if (useFadeTransition)
        {
            StartCoroutine(TransitionWithFade());
        }
        else
        {
            SceneManager.LoadScene(exteriorSceneName);
        }
    }
    
    private bool SceneExists(string sceneName)
    {
        // 빌드 설정에 포함된 씬인지 확인
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneNameInBuild = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            
            if (sceneNameInBuild == sceneName)
            {
                return true;
            }
        }
        
        return false;
    }
    
    private System.Collections.IEnumerator TransitionWithFade()
    {
        yield return new WaitForSeconds(transitionDuration);
        SceneManager.LoadScene(exteriorSceneName);
    }
    
    public override bool CanInteract()
    {
        return base.CanInteract() && !isTransitioning;
    }
}

