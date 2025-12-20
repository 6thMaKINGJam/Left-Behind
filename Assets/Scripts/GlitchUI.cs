using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

/// <summary>
/// 화면 전체에 노이즈 이미지를 표시하는 글리치 UI 효과
/// </summary>
public class GlitchUI : MonoBehaviour
{
    public static GlitchUI Instance { get; private set; }
    
    [Header("UI 설정")]
    [SerializeField] private Image glitchImage; // 노이즈 이미지 컴포넌트
    [SerializeField] private Sprite noiseSprite; // 노이즈 스프라이트 (선택사항)
    [SerializeField] private TextMeshProUGUI glitchMessage; // 글리치 메시지 텍스트
    
    [Header("효과 설정")]
    [SerializeField] private float defaultDuration = 0.5f; // 기본 지속 시간
    [SerializeField] private Color glitchColor = Color.white; // 노이즈 색상
    
    private Canvas canvas;
    private bool isShowing = false;
    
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
        
        SetupUI();
    }
    
    /// <summary>
    /// UI 초기 설정
    /// </summary>
    private void SetupUI()
    {
        // Canvas 찾기 또는 생성
        canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            // Canvas가 없으면 생성
            GameObject canvasObj = new GameObject("GlitchCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999; // 최상위에 표시
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Canvas의 자식으로 현재 오브젝트 설정
            transform.SetParent(canvas.transform, false);
        }
        
        // Image 컴포넌트가 없으면 생성
        if (glitchImage == null)
        {
            glitchImage = GetComponent<Image>();
            if (glitchImage == null)
            {
                glitchImage = gameObject.AddComponent<Image>();
            }
        }
        
        // RectTransform 설정 (전체 화면 덮기)
        RectTransform rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.sizeDelta = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;
        }
        
        // 초기 상태: 숨김
        if (glitchImage != null)
        {
            glitchImage.enabled = false;
            glitchImage.color = glitchColor;
            
            // 노이즈 스프라이트가 설정되어 있으면 사용
            if (noiseSprite != null)
            {
                glitchImage.sprite = noiseSprite;
            }
        }
        
        // 글리치 메시지 초기 상태: 숨김
        if (glitchMessage != null)
        {
            glitchMessage.enabled = false;
        }
    }
    
    /// <summary>
    /// 글리치 효과 표시 (기본 지속 시간 사용)
    /// </summary>
    public void ShowGlitch()
    {
        ShowGlitch(defaultDuration);
    }
    
    /// <summary>
    /// 글리치 효과 표시 (지속 시간 지정)
    /// </summary>
    public void ShowGlitch(float duration)
    {
        if (isShowing)
        {
            // 이미 표시 중이면 기존 코루틴 중지하고 새로 시작
            StopAllCoroutines();
        }
        
        StartCoroutine(GlitchCoroutine(duration));
    }
    
    /// <summary>
    /// 글리치 효과 코루틴
    /// </summary>
    private IEnumerator GlitchCoroutine(float duration)
    {
        isShowing = true;
        
        // 이미지 표시
        if (glitchImage != null)
        {
            glitchImage.enabled = true;
        }
        
        // 글리치 메시지 표시
        if (glitchMessage != null)
        {
            glitchMessage.enabled = true;
        }
        
        // 지정된 시간 대기
        yield return new WaitForSeconds(duration);
        
        // 이미지 숨김
        if (glitchImage != null)
        {
            glitchImage.enabled = false;
        }
        
        // 글리치 메시지 숨김
        if (glitchMessage != null)
        {
            glitchMessage.enabled = false;
        }
        
        isShowing = false;
    }
    
    /// <summary>
    /// 글리치 효과 즉시 숨김
    /// </summary>
    public void HideGlitch()
    {
        StopAllCoroutines();
        
        if (glitchImage != null)
        {
            glitchImage.enabled = false;
        }
        
        if (glitchMessage != null)
        {
            glitchMessage.enabled = false;
        }
        
        isShowing = false;
    }
    
    /// <summary>
    /// 노이즈 스프라이트 설정
    /// </summary>
    public void SetNoiseSprite(Sprite sprite)
    {
        noiseSprite = sprite;
        if (glitchImage != null)
        {
            glitchImage.sprite = sprite;
        }
    }
    
    /// <summary>
    /// 노이즈 색상 설정
    /// </summary>
    public void SetGlitchColor(Color color)
    {
        glitchColor = color;
        if (glitchImage != null)
        {
            glitchImage.color = color;
        }
    }
    
    /// <summary>
    /// 현재 표시 중인지 확인
    /// </summary>
    public bool IsShowing()
    {
        return isShowing;
    }
    
    /// <summary>
    /// 글리치 메시지 텍스트 설정
    /// </summary>
    public void SetGlitchMessage(string message)
    {
        if (glitchMessage != null)
        {
            glitchMessage.text = message;
        }
    }
}

