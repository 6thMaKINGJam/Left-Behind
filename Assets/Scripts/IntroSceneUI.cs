using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// IntroScene의 UI를 관리하는 스크립트
/// 게임 시작 및 게임 종료 버튼 처리
/// </summary>
public class IntroSceneUI : MonoBehaviour
{
    [Header("UI 버튼")]
    [SerializeField] private Button startGameButton;
    [SerializeField] private Button quitGameButton;

    void Start()
    {
        // 버튼 이벤트 연결
        if (startGameButton != null)
        {
            startGameButton.onClick.AddListener(OnStartGameClicked);
        }
        else
        {
            Debug.LogWarning("[IntroSceneUI] 시작 버튼이 할당되지 않았습니다.");
        }

        if (quitGameButton != null)
        {
            quitGameButton.onClick.AddListener(OnQuitGameClicked);
        }
        else
        {
            Debug.LogWarning("[IntroSceneUI] 종료 버튼이 할당되지 않았습니다.");
        }
    }

    private void OnStartGameClicked()
    {
        Debug.Log("[IntroSceneUI] 게임 시작 버튼 클릭");
        
        // StageManager를 통해 Scene1로 이동
        if (StageManager.Instance != null)
        {
            Debug.Log("[IntroSceneUI] StageManager.Instance 찾음. LoadFirstStage() 호출");
            StageManager.Instance.LoadFirstStage();
        }
        else
        {
            Debug.LogError("[IntroSceneUI] StageManager.Instance가 null입니다. PersistentScene에 StageManager가 있는지 확인하세요.");
        }
    }

    private void OnQuitGameClicked()
    {
        Debug.Log("[IntroSceneUI] 게임 종료 버튼 클릭");
        
        // 게임 종료 (에디터에서는 동작하지 않음)
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void OnDestroy()
    {
        // 이벤트 해제
        if (startGameButton != null)
        {
            startGameButton.onClick.RemoveListener(OnStartGameClicked);
        }
        
        if (quitGameButton != null)
        {
            quitGameButton.onClick.RemoveListener(OnQuitGameClicked);
        }
    }
}

