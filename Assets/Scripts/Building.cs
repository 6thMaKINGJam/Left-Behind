using UnityEngine;
using UnityEngine.SceneManagement;

public class Building : Interactable
{
    [Header("건물 설정")]
    [SerializeField] private string buildingName = "건물";
    [SerializeField] private string interiorSceneName = "BuildingInterior"; // 건물 내부 씬 이름
    
    [Header("씬 전환 설정")]
    [SerializeField] private bool useFadeTransition = true; // 페이드 전환 사용 여부
    [SerializeField] private float transitionDuration = 1f; // 전환 시간
    
    [Header("상호작용 프롬프트")]
    [SerializeField] private string interactionMessage = "건물로 들어가기 (E 또는 Space)";
    
    private bool isTransitioning = false;
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        if (isTransitioning)
        {
            Debug.LogWarning("[Building] 이미 씬 전환 중입니다.");
            return;
        }
        
        // 씬 전환 시작
        EnterBuilding();
    }
    
    private void EnterBuilding()
    {
        if (string.IsNullOrEmpty(interiorSceneName))
        {
            Debug.LogError($"[Building] {buildingName}: 건물 내부 씬 이름이 설정되지 않았습니다!");
            return;
        }
        
        // 씬이 존재하는지 확인
        if (!SceneExists(interiorSceneName))
        {
            Debug.LogError($"[Building] {buildingName}: '{interiorSceneName}' 씬을 찾을 수 없습니다!");
            return;
        }
        
        isTransitioning = true;
        
        Debug.Log($"[Building] {buildingName}로 들어갑니다...");
        
        if (useFadeTransition)
        {
            // 페이드 전환 사용 (추후 구현 가능)
            StartCoroutine(TransitionWithFade());
        }
        else
        {
            // 즉시 씬 전환
            SceneManager.LoadScene(interiorSceneName);
        }
    }
    
    private System.Collections.IEnumerator TransitionWithFade()
    {
        // TODO: 페이드 효과 구현 (FadeManager 등이 있다면 사용)
        // 현재는 단순히 대기 후 전환
        
        yield return new WaitForSeconds(transitionDuration);
        
        SceneManager.LoadScene(interiorSceneName);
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
    
    public override bool CanInteract()
    {
        return base.CanInteract() && !isTransitioning;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 플레이어가 건물 근처에 오면 상호작용 가능 표시 (선택사항)
        if (other.CompareTag("Player"))
        {
            // 여기에 UI 표시 로직 추가 가능
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        // 플레이어가 건물에서 멀어지면 UI 숨김 (선택사항)
        if (other.CompareTag("Player"))
        {
            // 여기에 UI 숨김 로직 추가 가능
        }
    }
}

