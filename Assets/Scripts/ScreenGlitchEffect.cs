using UnityEngine;
using System.Collections;

/// <summary>
/// 화면 깨짐 효과 (글리치 효과)
/// 맵 경계 이탈 시 화면에 글리치 효과를 표시
/// </summary>
public class ScreenGlitchEffect : MonoBehaviour
{
    public static ScreenGlitchEffect Instance { get; private set; }
    
    [Header("글리치 효과 설정")]
    [SerializeField] private Material glitchMaterial; // 글리치 머티리얼 (선택사항)
    [SerializeField] private float glitchIntensity = 1f;
    
    [Header("화면 효과")]
    [SerializeField] private bool useColorShift = true; // 색상 변화 사용
    [SerializeField] private bool useScreenShake = false; // 화면 흔들림 사용 (CameraShake와 중복 방지를 위해 기본값 false)
    [SerializeField] private bool useNoise = true; // 노이즈 효과 사용
    
    private Camera mainCamera;
    private Vector3 originalCameraPosition;
    private bool isGlitching = false;
    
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
        
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }
        
        if (mainCamera != null)
        {
            originalCameraPosition = mainCamera.transform.localPosition;
        }
    }
    
    /// <summary>
    /// 글리치 효과 트리거
    /// </summary>
    public void TriggerGlitch(float duration)
    {
        if (isGlitching) return;
        
        StartCoroutine(GlitchCoroutine(duration));
    }
    
    private IEnumerator GlitchCoroutine(float duration)
    {
        isGlitching = true;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            
            // 화면 흔들림
            if (useScreenShake && mainCamera != null)
            {
                Vector3 randomOffset = Random.insideUnitCircle * 0.1f;
                mainCamera.transform.localPosition = originalCameraPosition + randomOffset;
            }
            
            // 색상 변화 (간단한 방법)
            if (useColorShift && mainCamera != null)
            {
                // 카메라의 배경색을 약간 변경 (선택사항)
                // mainCamera.backgroundColor = Color.Lerp(Color.white, Color.red, Random.value * 0.1f);
            }
            
            yield return null;
        }
        
        // 원래 위치로 복귀
        if (mainCamera != null)
        {
            mainCamera.transform.localPosition = originalCameraPosition;
        }
        
        isGlitching = false;
    }
    
    /// <summary>
    /// 글리치 효과 즉시 중지
    /// </summary>
    public void StopGlitch()
    {
        StopAllCoroutines();
        isGlitching = false;
        
        if (mainCamera != null)
        {
            mainCamera.transform.localPosition = originalCameraPosition;
        }
    }
}

