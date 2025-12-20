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
        
        // 버튼 이벤트 연결
        if (yesButton != null)
        {
            yesButton.onClick.AddListener(OnYesClicked);
        }
        
        if (noButton != null)
        {
            noButton.onClick.AddListener(OnNoClicked);
        }
    }
    
    /// <summary>
    /// 확인 다이얼로그 표시
    /// </summary>
    public void Show(string message, Action onYes = null, Action onNo = null)
    {
        // 메시지 설정
        if (messageText != null)
        {
            messageText.text = message;
        }
        
        // 콜백 저장
        onYesCallback = onYes;
        onNoCallback = onNo;
        
        // 패널 표시
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(true);
        }
        
        // 플레이어 입력 비활성화 (선택사항)
        // PlayerController.Instance?.SetCanMove(false);
    }
    
    /// <summary>
    /// 다이얼로그 숨기기
    /// </summary>
    public void Hide()
    {
        if (dialogPanel != null)
        {
            dialogPanel.SetActive(false);
        }
        
        // 콜백 초기화
        onYesCallback = null;
        onNoCallback = null;
        
        // 플레이어 입력 재개 (선택사항)
        // PlayerController.Instance?.SetCanMove(true);
    }
    
    /// <summary>
    /// 예 버튼 클릭
    /// </summary>
    private void OnYesClicked()
    {
        // 콜백 실행
        onYesCallback?.Invoke();
        
        // 다이얼로그 숨기기
        Hide();
    }
    
    /// <summary>
    /// 아니오 버튼 클릭
    /// </summary>
    private void OnNoClicked()
    {
        // 콜백 실행
        onNoCallback?.Invoke();
        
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

