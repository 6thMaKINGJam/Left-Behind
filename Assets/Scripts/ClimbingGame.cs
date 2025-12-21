using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ClimbingGame : MonoBehaviour
{
    [Header("설정 값")]
    public float slideSpeed = 1.0f;
    public float upwardForce = 1.5f;
    public float targetY = 10.0f;
    public float failY = -5.0f;
    public string nextSceneName = "Scene6";
    public string activeSceneName = "Scene5"; 

    [Header("스프라이트 설정")]
    [Tooltip("Scene5에서 플레이어가 보여줄 이미지")]
    public Sprite climbingSprite;    
    private Sprite originalSprite;   
    private SpriteRenderer playerSR; 

    [Header("UI 연결")]
    public Slider progressSlider;
    public GameObject resultPanel;
    public TMPro.TextMeshProUGUI resultText;
    public TMPro.TextMeshProUGUI buttonText;

    private bool isGameOver = false;
    private Animator playerAnimator; // 내부 참조용

   private void Start() 
{
    if (SceneManager.GetActiveScene().name != activeSceneName) return; 

    // PlayerController.Instance가 확실히 있는지 확인
    if (PlayerController.Instance != null)
    {
        GameObject playerObj = PlayerController.Instance.gameObject;
        PlayerController.Instance.enabled = false; 

        // 1. 애니메이터 처리: 끄는 것만으로 부족할 때가 있으므로 아예 비활성화
        if (playerObj.TryGetComponent(out playerAnimator))
        {
            // 애니메이터가 현재 수행중인 모든 동작을 멈추고 컴포넌트를 끔
            playerAnimator.Rebind(); // 상태 초기화
            playerAnimator.enabled = false; 
        }

        // 2. SpriteRenderer 처리
        if (playerObj.TryGetComponent(out playerSR))
        {
            originalSprite = playerSR.sprite; 
            if (climbingSprite != null) 
            {
                playerSR.sprite = climbingSprite; 
                Debug.Log("스프라이트 교체 완료: " + climbingSprite.name);
            }
        }

        if (playerObj.TryGetComponent(out Rigidbody2D rb))
        {
            rb.simulated = false; 
        }
    }
}
    void Update()
    {
        if (SceneManager.GetActiveScene().name != activeSceneName || isGameOver) return;

        // 아래로 흐르는 효과
        transform.Translate(Vector3.down * slideSpeed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            GoUp();
        }

        CheckStatus();
        UpdateUI();
    }

    void GoUp()
    {
        transform.Translate(Vector3.up * upwardForce);
        if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.1f, 0.2f);
    }

    void CheckStatus()
    {
        if (transform.position.y >= targetY)
        {
            EndGame("축하합니다! 성공!", "다음 단계로");
        } 
        else if (transform.position.y <= failY) 
        {
            EndGame("실패했습니다...", "다시 시도...");
        }
    }

    void EndGame(string message, string btnText)
    {
        isGameOver = true;
        resultPanel.SetActive(true);
        resultText.text = message;
        if (buttonText != null) buttonText.text = btnText;
    }

    public void OnResultButtonClick()
    {
        Time.timeScale = 1f;

        if (!resultText.text.Contains("성공"))
        {
            // 실패 시 씬 재시작 (Start에서 다시 모든 게 초기화됨)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Additive);
        } 
        else
        {
            // 성공 시 복구 로직
            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.enabled = true;
                
                // 애니메이터 다시 켜기
                if (playerAnimator != null) playerAnimator.enabled = true;

                // 원래 스프라이트로 복구
                if (playerSR != null && originalSprite != null)
                {
                    playerSR.sprite = originalSprite;
                }

                if (PlayerController.Instance.TryGetComponent(out Rigidbody2D rb))
                {
                    rb.simulated = true;
                }

                if (StageManager.Instance != null)
                {
                    Debug.Log("ClimbingGame: StageManager를 통해 다음 스테이지로 이동 시도");
                    StageManager.Instance.ProceedNext(); // LossManager가 있다면 거쳐가고, 없다면 LoadNextStage 호출함
                }
                else
                {
                    // 백업용 (StageManager가 없을 때만)
                    SceneManager.LoadScene(nextSceneName);
                }
            }
            //SceneManager.LoadScene(nextSceneName);

        }
    }

    void UpdateUI()
    {
        if (progressSlider != null)
        {
            float progress = Mathf.InverseLerp(failY, targetY, transform.position.y);
            progressSlider.value = progress;
        }
    }
}