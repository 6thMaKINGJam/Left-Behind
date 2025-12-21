using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// PersistentScene에 있는 MiniGamePanel을 관리하는 매니저
/// StabilizationDevice가 이 매니저를 통해 UI에 접근
/// </summary>
public class MinigameUIManager : MonoBehaviour
{
    public static MinigameUIManager Instance { get; private set; }

    [Header("UI 패널")]
    [SerializeField] private GameObject miniGameUIPanel;
    
    [Header("UI 텍스트 요소")]
    [SerializeField] private TMPro.TextMeshProUGUI hitCountText;
    [SerializeField] private TMPro.TextMeshProUGUI timeRemainingText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            
            // 즉시 UI 비활성화 (Awake에서 처리)
            if (miniGameUIPanel != null)
            {
                miniGameUIPanel.SetActive(false);
            }
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // 초기 상태: UI 비활성화 (확실하게)
        EnsureUIIsInactive();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬 전환 시 항상 UI 비활성화 (미니게임이 진행 중이 아닐 때)
        EnsureUIIsInactive();
    }

    /// <summary>
    /// UI가 비활성화 상태인지 확인하고 필요시 비활성화
    /// 미니게임이 진행 중이 아닐 때만 비활성화
    /// </summary>
    private void EnsureUIIsInactive()
    {
        // 미니게임이 진행 중이 아닐 때만 비활성화
        if (!StabilizationDevice.IsMinigameActive && miniGameUIPanel != null && miniGameUIPanel.activeSelf)
        {
            miniGameUIPanel.SetActive(false);
        }
    }

    /// <summary>
    /// 미니게임 UI 패널 반환
    /// </summary>
    public GameObject GetUIPanel()
    {
        return miniGameUIPanel;
    }

    /// <summary>
    /// 연타 횟수 텍스트 반환
    /// </summary>
    public TMPro.TextMeshProUGUI GetHitCountText()
    {
        return hitCountText;
    }

    /// <summary>
    /// 남은 시간 텍스트 반환
    /// </summary>
    public TMPro.TextMeshProUGUI GetTimeRemainingText()
    {
        return timeRemainingText;
    }

    /// <summary>
    /// UI 패널 표시
    /// </summary>
    public void ShowUIPanel()
    {
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(true);
        }
    }

    /// <summary>
    /// UI 패널 숨김
    /// </summary>
    public void HideUIPanel()
    {
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
    }

    
}

