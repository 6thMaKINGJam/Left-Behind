using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// 미니게임 성공/실패 팝업 메시지
/// </summary>
public class MinigamePopup : MonoBehaviour
{
    public static MinigamePopup Instance { get; private set; }
    
    [Header("UI 요소")]
    [SerializeField] private GameObject popupPanel; // 팝업 패널
    [SerializeField] private TextMeshProUGUI messageText; // 메시지 텍스트
    
    [Header("설정")]
    [SerializeField] private float displayDuration = 2f; // 표시 지속 시간 (초)
    [SerializeField] private bool autoHide = true; // 자동으로 숨기기
    
    private Coroutine currentCoroutine;
    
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
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }
    
    /// <summary>
    /// 성공 메시지 표시
    /// </summary>
    public void ShowSuccess(string message = "안정화 장치가 깨졌다. 나아가자.")
    {
        ShowMessage(message);
    }
    
    /// <summary>
    /// 실패 메시지 표시
    /// </summary>
    public void ShowFailure(string message = "안정화 장치 해제에 실패했다. 다시 시도하자.")
    {
        ShowMessage(message);
    }
    
    /// <summary>
    /// 메시지 표시
    /// </summary>
    public void ShowMessage(string message, float duration = -1f)
    {
        // 기존 코루틴 중지
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        
        // 메시지 설정
        if (messageText != null)
        {
            messageText.text = message;
        }
        
        // 팝업 표시
        if (popupPanel != null)
        {
            popupPanel.SetActive(true);
        }
        
        // 자동 숨김
        if (autoHide)
        {
            float hideDuration = duration > 0 ? duration : displayDuration;
            currentCoroutine = StartCoroutine(HideAfterDelay(hideDuration));
        }
    }
    
    /// <summary>
    /// 팝업 숨기기
    /// </summary>
    public void Hide()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }
        
        if (popupPanel != null)
        {
            popupPanel.SetActive(false);
        }
    }
    
    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Hide();
    }
    
    /// <summary>
    /// 표시 지속 시간 설정
    /// </summary>
    public void SetDisplayDuration(float duration)
    {
        displayDuration = duration;
    }
}

