using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI 버튼을 사용하는 스테이지 출구
/// 버튼 클릭 시 다음 스테이지로 이동
/// </summary>
public class StageExitButton : MonoBehaviour
{
    [Header("UI 버튼")]
    [SerializeField] private Button exitButton;
    
    [Header("출구 설정")]
    [SerializeField] private string exitMessage = "다음 지역으로 이동합니다...";
    
    void Start()
    {
        // 버튼이 없으면 자동으로 찾기
        if (exitButton == null)
        {
            exitButton = GetComponent<Button>();
        }
        
        // 버튼 이벤트 연결
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnExitButtonClicked);
        }
        else
        {
            Debug.LogError("[StageExitButton] 버튼을 찾을 수 없습니다. Button 컴포넌트를 추가하거나 Inspector에서 할당해주세요.");
        }
    }
    
    private void OnExitButtonClicked()
    {
        Debug.Log($"[StageExitButton] {exitMessage}");
        
        if (StageManager.Instance != null)
        {
            StageManager.Instance.ProceedNext();
        }
        else
        {
            Debug.LogError("[StageExitButton] StageManager를 찾을 수 없습니다.");
        }
    }
    
    void OnDestroy()
    {
        // 이벤트 해제
        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(OnExitButtonClicked);
        }
    }
}

