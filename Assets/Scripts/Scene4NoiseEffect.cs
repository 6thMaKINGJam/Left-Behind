using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Scene4에서 플레이어가 북쪽으로 이동할 때 화면 전체에 반투명한 노이즈 효과를 표시
/// </summary>
public class Scene4NoiseEffect : MonoBehaviour
{
    [Header("노이즈 설정")]
    [SerializeField] private float noiseIntensity = 0.3f; // 노이즈 강도 (0~1)
    [SerializeField] private float noiseSpeed = 5f; // 노이즈 변화 속도
    [SerializeField] private int noiseTextureSize = 256; // 노이즈 텍스처 크기
    
    private RawImage noiseImage;
    private Texture2D noiseTexture;
    private bool isShowingNoise = false;
    private float noiseTimer = 0f;
    
    private void Awake()
    {
        // Canvas 생성 또는 찾기
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("NoiseCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999; // 최상위 레이어
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }
        
        // RawImage 생성
        GameObject noiseObj = new GameObject("NoiseOverlay");
        noiseObj.transform.SetParent(canvas.transform, false);
        
        RectTransform rectTransform = noiseObj.AddComponent<RectTransform>();
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.sizeDelta = Vector2.zero;
        rectTransform.anchoredPosition = Vector2.zero;
        
        noiseImage = noiseObj.AddComponent<RawImage>();
        noiseImage.color = new Color(1f, 1f, 1f, 0f); // 초기 투명도 0
        
        // 노이즈 텍스처 생성
        noiseTexture = new Texture2D(noiseTextureSize, noiseTextureSize, TextureFormat.RGBA32, false);
        noiseTexture.filterMode = FilterMode.Point;
        noiseImage.texture = noiseTexture;
        
        // 초기 상태: 비활성화
        noiseObj.SetActive(false);
    }
    
    private void Update()
    {
        // Scene4인지 확인
        if (SceneManager.GetActiveScene().name != "Scene4")
        {
            if (isShowingNoise)
            {
                HideNoise();
            }
            return;
        }
        
        // PlayerController 확인 후 이동 방향 체크
        if (PlayerController.Instance != null)
        {
            CheckPlayerMovement();
        }
    }
    
    private void CheckPlayerMovement()
    {
        // 현재 입력 확인
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        // 북쪽 이동 확인 (vertical > 0, horizontal은 거의 0)
        // PlayerController의 대각선 이동 방지 로직과 동일하게 처리
        bool isMovingNorth = vertical > 0 && Mathf.Abs(horizontal) < 0.1f;
        
        if (isMovingNorth)
        {
            if (!isShowingNoise)
            {
                ShowNoise();
            }
            UpdateNoiseTexture();
        }
        else
        {
            if (isShowingNoise)
            {
                HideNoise();
            }
        }
    }
    
    private void ShowNoise()
    {
        if (noiseImage != null && noiseImage.gameObject != null)
        {
            noiseImage.gameObject.SetActive(true);
            isShowingNoise = true;
            noiseTimer = 0f;
        }
    }
    
    private void HideNoise()
    {
        if (noiseImage != null && noiseImage.gameObject != null)
        {
            noiseImage.gameObject.SetActive(false);
            isShowingNoise = false;
        }
    }
    
    private void UpdateNoiseTexture()
    {
        if (noiseTexture == null || !isShowingNoise) return;
        
        noiseTimer += Time.deltaTime * noiseSpeed;
        
        // 노이즈 생성
        for (int x = 0; x < noiseTextureSize; x++)
        {
            for (int y = 0; y < noiseTextureSize; y++)
            {
                // Perlin 노이즈 사용하여 랜덤 값 생성
                float noiseValue = Mathf.PerlinNoise(
                    (x * 0.1f) + noiseTimer,
                    (y * 0.1f) + noiseTimer
                );
                
                // 반투명 처리 (알파값)
                Color color = new Color(
                    noiseValue,
                    noiseValue,
                    noiseValue,
                    noiseIntensity
                );
                
                noiseTexture.SetPixel(x, y, color);
            }
        }
        
        noiseTexture.Apply();
        
        // RawImage 알파값 업데이트
        if (noiseImage != null)
        {
            noiseImage.color = new Color(1f, 1f, 1f, noiseIntensity);
        }
    }
    
    private void OnDestroy()
    {
        if (noiseTexture != null)
        {
            Destroy(noiseTexture);
        }
    }
}

