using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class StabilizationDevice : Interactable
{
    /// <summary>
    /// 미니게임이 현재 진행 중인지 확인 (static)
    /// </summary>
    public static bool IsMinigameActive { get; private set; } = false;
    
    [Header("연타 미니게임 설정")]
    [SerializeField] private float timeLimit = 10f; // 제한 시간 (초)
    [SerializeField] private int requiredHits = 20; // 필요한 연타 횟수
    
    [Header("카메라 쉐이크 설정")]
    [SerializeField] private float shakeIntensity = 0.1f; // 쉐이크 강도
    [SerializeField] private float shakeDuration = 0.2f; // 각 연타마다 쉐이크 지속 시간
    
    [Header("UI 설정")]
    [SerializeField] private GameObject miniGameUIPanel; // 미니게임 UI 패널 (Inspector에서 할당하거나 자동 찾기)
    [SerializeField] private TextMeshProUGUI hitCountText; // 연타 횟수 텍스트
    [SerializeField] private TextMeshProUGUI timeRemainingText; // 남은 시간 텍스트
    
    [Header("UI 자동 찾기 설정")]
    [SerializeField] private bool autoFindUIPanel = true; // UI 패널 자동 찾기 (PersistentScene에서)
    [SerializeField] private string uiPanelName = "MiniGamePanel"; // 찾을 UI 패널 이름
    
    [Header("팝업 메시지 설정")]
    [SerializeField] private string successMessage = "안정화 장치가 깨졌다. 나아가자.";
    [SerializeField] private string failureMessage = "안정화 장치 해제에 실패했다. 다시 시도하자.";
    
    [Header("확인 다이얼로그 설정")]
    [SerializeField] private string confirmationMessage = "안정화 장치를 해제할까?";
    
    [Header("상태 표시 (디버그용)")]
    [SerializeField] private bool showDebugInfo = true;
    
    private bool isActive = false; // 미니게임이 활성화되어 있는지
    private bool isBroken = false; // 장치가 부서졌는지
    private float timeRemaining = 0f; // 남은 시간
    private int hitCount = 0; // 현재 연타 횟수
    private PlayerController currentPlayer;
    private PlayerController pendingPlayer; // 확인 다이얼로그 대기 중인 플레이어
    
    void Start()
    {
        // 초기 상태 설정
        isActive = false;
        isBroken = false;
        IsMinigameActive = false;
        
        // UI 패널 자동 찾기
        RefreshUIReferences();
        
        // 씬 전환 시 UI 다시 찾기
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        
        // 오브젝트가 파괴될 때 미니게임 상태 초기화
        if (IsMinigameActive)
        {
            IsMinigameActive = false;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬 전환 시 UI 참조 다시 찾기
        if (autoFindUIPanel)
        {
            RefreshUIReferences();
        }
    }

    /// <summary>
    /// UI 참조 새로고침 (씬 전환 시 호출)
    /// </summary>
    private void RefreshUIReferences()
    {
        // UI 패널 자동 찾기 (Inspector에서 할당되지 않은 경우)
        if (miniGameUIPanel == null)
        {
            FindMiniGameUIPanel();
        }
        
        // UI 초기화: 항상 비활성화 상태로 유지
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
        else if (MinigameUIManager.Instance != null)
        {
            // MinigameUIManager를 통해 비활성화
            MinigameUIManager.Instance.HideUIPanel();
        }
        else if (autoFindUIPanel)
        {
            Debug.LogWarning($"[StabilizationDevice] MiniGamePanel을 찾을 수 없습니다. " +
                           $"PersistentScene에 '{uiPanelName}'이 있는지 확인하거나 Inspector에서 직접 할당하세요.");
        }
    }

    /// <summary>
    /// PersistentScene에서 MiniGamePanel 찾기
    /// MinigameUIManager를 우선 사용하고, 없으면 직접 찾기
    /// </summary>
    private void FindMiniGameUIPanel()
    {
        // MinigameUIManager를 통해 찾기 (권장)
        if (MinigameUIManager.Instance != null)
        {
            miniGameUIPanel = MinigameUIManager.Instance.GetUIPanel();
            hitCountText = MinigameUIManager.Instance.GetHitCountText();
            timeRemainingText = MinigameUIManager.Instance.GetTimeRemainingText();
            
            if (miniGameUIPanel != null)
            {
                Debug.Log("[StabilizationDevice] MinigameUIManager를 통해 MiniGamePanel을 찾았습니다.");
                return;
            }
        }

        // MinigameUIManager가 없으면 직접 찾기
        GameObject foundPanel = GameObject.Find(uiPanelName);
        
        if (foundPanel != null)
        {
            miniGameUIPanel = foundPanel;
            Debug.Log($"[StabilizationDevice] '{uiPanelName}'을 직접 찾았습니다: {foundPanel.name}");
            
            // UI 패널에서 텍스트 컴포넌트 자동 찾기 (할당되지 않은 경우)
            if (hitCountText == null || timeRemainingText == null)
            {
                FindUIComponents();
            }
        }
        else
        {
            Debug.LogWarning($"[StabilizationDevice] MiniGamePanel을 찾을 수 없습니다. " +
                           $"PersistentScene에 MinigameUIManager 또는 '{uiPanelName}'이 있는지 확인하세요.");
        }
    }

    /// <summary>
    /// UI 패널 내부에서 텍스트 컴포넌트 찾기
    /// </summary>
    private void FindUIComponents()
    {
        if (miniGameUIPanel == null) return;

        // hitCountText 찾기
        if (hitCountText == null)
        {
            // 일반적으로 "HitCountText" 또는 "CountText" 등의 이름 사용
            TextMeshProUGUI[] allTexts = miniGameUIPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var text in allTexts)
            {
                if (text.name.Contains("Hit") || text.name.Contains("Count") || text.name.Contains("연타"))
                {
                    hitCountText = text;
                    Debug.Log($"[StabilizationDevice] HitCountText 자동 찾기: {text.name}");
                    break;
                }
            }
        }

        // timeRemainingText 찾기
        if (timeRemainingText == null)
        {
            TextMeshProUGUI[] allTexts = miniGameUIPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var text in allTexts)
            {
                if (text.name.Contains("Time") || text.name.Contains("시간") || text.name.Contains("Remaining"))
                {
                    timeRemainingText = text;
                    Debug.Log($"[StabilizationDevice] TimeRemainingText 자동 찾기: {text.name}");
                    break;
                }
            }
        }
    }
    
    
    void Update()
    {
        // 미니게임이 활성화되어 있으면
        if (isActive && !isBroken)
        {
            // 시간 감소
            timeRemaining -= Time.deltaTime;
            
            // UI 업데이트
            UpdateUI();
            
            // 시간 초과 시 실패
            if (timeRemaining <= 0f)
            {
                OnGameFailed();
            }
            
            // E키 또는 Space키 입력 감지 (연타)
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                OnHit();
            }
        }
    }
    
    private void UpdateUI()
    {
        if (hitCountText != null)
        {
            hitCountText.text = $"연타: {hitCount}/{requiredHits}";
        }
        
        if (timeRemainingText != null)
        {
            timeRemainingText.text = $"남은 시간: {timeRemaining:F1}초";
        }
    }
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        // 이미 부서진 장치(미니게임 클리어됨)인 경우
        if (isBroken)
        {
            Debug.Log("[StabilizationDevice] 장치가 이미 부서졌습니다. 다음 지역으로 나아가자 팝업 표시");
            
            // '다음 지역으로 나아가자' 팝업 표시
            if (MinigamePopup.Instance != null)
            {
                MinigamePopup.Instance.ShowSuccess("다음 지역으로 나아가자");
            }
            else
            {
                Debug.Log("[StabilizationDevice] 다음 지역으로 나아가자");
            }
            return;
        }
        
        // 이미 활성화되어 있으면 무시
        if (isActive)
        {
            return;
        }
        
        // 확인 다이얼로그 표시
        pendingPlayer = player;
        ShowConfirmationDialog();
    }
    
    /// <summary>
    /// 확인 다이얼로그 표시
    /// </summary>
    private void ShowConfirmationDialog()
    {
        if (ConfirmationDialog.Instance != null)
        {
            ConfirmationDialog.Instance.Show(
                confirmationMessage,
                onYes: () => {
                    // 예를 선택하면 미니게임 시작
                    if (pendingPlayer != null)
                    {
                        StartMiniGame(pendingPlayer);
                        pendingPlayer = null;
                    }
                },
                onNo: () => {
                    // 아니오를 선택하면 취소
                    pendingPlayer = null;
                }
            );
        }
        else
        {
            // ConfirmationDialog가 없으면 바로 미니게임 시작
            Debug.LogWarning("[StabilizationDevice] ConfirmationDialog를 찾을 수 없습니다. 바로 미니게임을 시작합니다.");
            StartMiniGame(pendingPlayer);
            pendingPlayer = null;
        }
    }
    
    private void StartMiniGame(PlayerController player)
    {
        currentPlayer = player;
        isActive = true;
        IsMinigameActive = true; // 미니게임 활성화 상태 설정
        timeRemaining = timeLimit;
        hitCount = 0;
        
        // 플레이어 이동 비활성화
        if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(false);
        }
        
        // UI 표시 (MinigameUIManager가 있으면 그것을 사용)
        if (MinigameUIManager.Instance != null)
        {
            MinigameUIManager.Instance.ShowUIPanel();
        }
        else if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(true);
        }
        
        UpdateUI();
        
        Debug.Log($"[StabilizationDevice] 연타 미니게임 시작! {timeLimit}초 안에 {requiredHits}번 연타하세요!");
        
        if (showDebugInfo)
        {
            Debug.Log($"[StabilizationDevice] E 또는 Space 키를 빠르게 연타하세요!");
        }
    }
    
    private void OnHit()
    {
        if (!isActive || isBroken) return;
        
        hitCount++;
        
        // 카메라 쉐이크 효과
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(shakeDuration, shakeIntensity);
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"[StabilizationDevice] 연타: {hitCount}/{requiredHits} | 남은 시간: {timeRemaining:F2}초");
        }
        
        // 목표 달성 시
        if (hitCount >= requiredHits)
        {
            OnGameSuccess();
        }
    }
    
    private void OnGameSuccess()
    {
        isActive = false;
        IsMinigameActive = false; // 미니게임 종료 상태 설정
        isBroken = true;
        
        // UI 숨김 (MinigameUIManager가 있으면 그것을 사용)
        if (MinigameUIManager.Instance != null)
        {
            MinigameUIManager.Instance.HideUIPanel();
        }
        else if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
        
        Debug.Log("[StabilizationDevice] 성공! 장치가 부서졌습니다.");
        
        // 성공 팝업 메시지 표시
        if (MinigamePopup.Instance != null)
        {
            MinigamePopup.Instance.ShowSuccess(successMessage);
        }

        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(true);
        }
        else if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(true);
        }
        
        // 플레이어 이동 재개
        /*if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(true);
        }*/
        
        // 카메라 쉐이크 중지
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.StopShake();
        }
        
        // 상실 선택창 표시
        if (LossManager.Instance != null)
        {
           // LossManager.Instance.ShowLossSelection();
        }
        else
        {
            Debug.LogWarning("[StabilizationDevice] LossManager를 찾을 수 없습니다!");
        }
        
        Time.timeScale = 1f;
        // 장치 비활성화 또는 파괴 효과
        OnDeviceBroken();
    }
    
    private void OnGameFailed()
    {
        isActive = false;
        IsMinigameActive = false; // 미니게임 종료 상태 설정
        
        // UI 숨김 (MinigameUIManager가 있으면 그것을 사용)
        if (MinigameUIManager.Instance != null)
        {
            MinigameUIManager.Instance.HideUIPanel();
        }
        else if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
        
        Debug.Log("[StabilizationDevice] 실패! 시간이 초과되었습니다.");
        
        // 실패 팝업 메시지 표시
        if (MinigamePopup.Instance != null)
        {
            MinigamePopup.Instance.ShowFailure(failureMessage);
        }
        
        // 플레이어 이동 재개
        if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(true);
        }
        
        // 카메라 쉐이크 중지
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.StopShake();
        }
        
        // 실패 시 재시도 가능하도록 상태 초기화
        canInteract = true;
    }
    
    private void OnDeviceBroken()
    {
        // 장치가 부서진 효과
        // 예: 스프라이트 변경, 파티클 효과, 사운드 등
        
        // 더 이상 상호작용 불가능하도록 설정
        canInteract = false;
        
        // 오브젝트 비활성화 (선택사항)
        // gameObject.SetActive(false);
    }
    
    public override bool CanInteract()
    {
        // 이미 부서진 경우에도 상호작용 가능 (팝업 표시용)
        return base.CanInteract() && !isActive;
    }

    /// <summary>
    /// 미니게임을 클리어했는지 확인 (public)
    /// </summary>
    public bool IsCleared()
    {
        return isBroken;
    }
}

