using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Scene1 인트로 시퀀스 전용 독백 UI
/// </summary>
public class MonologueUI : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private GameObject monologuePanel;
    [SerializeField] private TextMeshProUGUI monologueText;
    
    [Header("애니메이션 설정")]
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private bool useTypingEffect = true;
    [SerializeField] private float fadeOutDuration = 1.5f; // 페이드 아웃 시간
    
    private bool isTyping = false;
    private string currentMonologue;
    private CanvasGroup canvasGroup;
    private bool isFadingOut = false;
    
    void Start()
    {
        // 초기에는 독백 UI 숨김
        if (monologuePanel != null)
        {
            monologuePanel.SetActive(false);
            
            // CanvasGroup이 없으면 자동으로 추가
            canvasGroup = monologuePanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = monologuePanel.AddComponent<CanvasGroup>();
            }
            
            // 초기 알파값 설정
            canvasGroup.alpha = 0f;
        }
    }
    
    public void ShowMonologue(string monologue)
    {
        if (monologuePanel != null)
        {
            monologuePanel.SetActive(true);
            
            // 페이드 인 효과
            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
            }
        }
        
        currentMonologue = monologue;
        isFadingOut = false;
        
        if (useTypingEffect)
        {
            StartCoroutine(TypeMonologue(monologue));
        }
        else
        {
            if (monologueText != null)
            {
                monologueText.text = monologue;
            }
        }
    }
    
    private System.Collections.IEnumerator TypeMonologue(string monologue)
    {
        isTyping = true;
        
        if (monologueText != null)
        {
            monologueText.text = "";
            
            foreach (char letter in monologue.ToCharArray())
            {
                monologueText.text += letter;
                yield return new WaitForSeconds(typingSpeed);
            }
        }
        
        isTyping = false;
    }
    
    public void HideMonologue()
    {
        if (isFadingOut)
        {
            return; // 이미 페이드 아웃 중이면 무시
        }
        
        StartCoroutine(FadeOutMonologue());
    }
    
    private System.Collections.IEnumerator FadeOutMonologue()
    {
        isFadingOut = true;
        
        // 타이핑 중이면 즉시 완료
        if (isTyping)
        {
            SkipTyping();
        }
        
        // 페이드 아웃 효과
        if (canvasGroup != null && monologuePanel != null && monologuePanel.activeSelf)
        {
            float startAlpha = canvasGroup.alpha;
            float elapsed = 0f;
            
            while (elapsed < fadeOutDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / fadeOutDuration;
                // 부드러운 페이드 아웃을 위한 easing
                t = Mathf.SmoothStep(0f, 1f, t);
                
                canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
                yield return null;
            }
            
            canvasGroup.alpha = 0f;
        }
        
        // 패널 비활성화
        if (monologuePanel != null)
        {
            monologuePanel.SetActive(false);
        }
        
        isFadingOut = false;
        isTyping = false;
    }
    
    public bool IsFadingOut()
    {
        return isFadingOut;
    }
    
    public bool IsTyping()
    {
        return isTyping;
    }
    
    public void SkipTyping()
    {
        if (isTyping && monologueText != null)
        {
            StopAllCoroutines();
            monologueText.text = currentMonologue;
            isTyping = false;
        }
    }
}

