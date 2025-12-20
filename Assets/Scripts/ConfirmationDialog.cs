using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/// <summary>
/// 예/아니오 확인 다이얼로그
/// </summary>
public class ConfirmationDialog : MonoBehaviour
{
    public static ConfirmationDialog Instance { get; private set; }
    
    [Header("UI 요소")]
    [SerializeField] private GameObject dialogPanel; // 다이얼로그 패널
    [SerializeField] private TextMeshProUGUI messageText; // 메시지 텍스트
    [SerializeField] private Button yesButton; // 예 버튼
    [SerializeField] private Button noButton; // 아니오 버튼
    
    private Action onYesCallback; // 예 버튼 클릭 시 콜백
    private Action onNoCallback; // 아니오 버튼 클릭 시 콜백
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // 초기 상태: 숨김
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }
    }

    void Start()
    {
        // 버튼 이벤트 연결 (Start에서 처리하여 Inspector 할당 후 연결)
        SetupButtons();
    }

    private void SetupButtons()
    {
        // 기존 리스너 제거 후 다시 연결 (중복 방지)
        if (yesButton != null)
        {
            yesButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(OnYesClicked);
            Debug.Log("[ConfirmationDialog] Yes 버튼 이벤트 연결 완료");
        }
        else
        {
            Debug.LogWarning("[ConfirmationDialog] Yes 버튼이 할당되지 않았습니다.");
        }
        
        if (noButton != null)
        {
            noButton.onClick.RemoveAllListeners();
            noButton.onClick.AddListener(OnNoClicked);
            Debug.Log("[ConfirmationDialog] No 버튼 이벤트 연결 완료");
        }
        else
        {
            Debug.LogWarning("[ConfirmationDialog] No 버튼이 할당되지 않았습니다.");
        }
    }
    
    /// <summary>
    /// 확인 다이얼로그 표시
    /// </summary>
    public void Show(string message, Action onYes = null, Action onNo = null)
    {
        Debug.Log($"[ConfirmationDialog] Show 호출: {message}");
        
        // 버튼이 제대로 연결되어 있는지 확인
        if (yesButton == null || noButton == null)
        {
            Debug.LogWarning("[ConfirmationDialog] 버튼이 할당되지 않았습니다. Inspector에서 확인하세요.");
            SetupButtons(); // 다시 시도
        }
        
        // 메시지 설정
        if (messageText != null)
        {
            messageText.text = message;
        }
        else
        {
            Debug.LogWarning("[ConfirmationDialog] MessageText가 할당되지 않았습니다.");
        }
        
        // 콜백 저장
        onYesCallback = onYes;
        onNoCallback = onNo;
        
        // 패널 표시
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(true);
            Debug.Log("[ConfirmationDialog] 다이얼로그 패널 활성화");
        }
        else
        {
            Debug.LogError("[ConfirmationDialog] DialogPanel이 할당되지 않았습니다!");
        }
        
        // 플레이어 입력 비활성화
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(false);
        }
    }
    
    /// <summary>
    /// 다이얼로그 숨기기
    /// </summary>
    public void Hide()
    {
        Debug.Log("[ConfirmationDialog] Hide 호출");
        
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }
        
        // 콜백 초기화
        onYesCallback = null;
        onNoCallback = null;
        
        // 플레이어 입력 재개
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(true);
        }
    }

    void OnDestroy()
    {
        // 이벤트 리스너 정리
        if (yesButton != null)
        {
            yesButton.onClick.RemoveAllListeners();
        }
        
        if (noButton != null)
        {
            noButton.onClick.RemoveAllListeners();
        }
    }
    
    /// <summary>
    /// 예 버튼 클릭
    /// </summary>
    private void OnYesClicked()
    {
        Debug.Log("[ConfirmationDialog] Yes 버튼 클릭됨");
        
        // 콜백 실행
        if (onYesCallback != null)
        {
            onYesCallback.Invoke();
        }
        
        // 다이얼로그 숨기기
        Hide();
    }
    
    /// <summary>
    /// 아니오 버튼 클릭
    /// </summary>
    private void OnNoClicked()
    {
        Debug.Log("[ConfirmationDialog] No 버튼 클릭됨");
        
        // 콜백 실행
        if (onNoCallback != null)
        {
            onNoCallback.Invoke();
        }
        
        // 다이얼로그 숨기기
        Hide();
    }
    
    /// <summary>
    /// 현재 표시 중인지 확인
    /// </summary>
    public bool IsShowing()
    {
        return dialogPanel != null && dialogPanel.activeSelf;
    }
}

