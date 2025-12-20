using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 10f;
    
    private Vector2 moveInput;
    private Vector2 currentVelocity;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float speedMul = 1f; //속도에 곱할 값 (속도 감소 함수에서 씀)
    
    [Header("상호작용 설정")]
    [SerializeField] private float interactionRange = 1f;
    [SerializeField] private LayerMask interactableLayer;
    
    private Interactable currentInteractable;
    private bool canMove = true;
    
    void Awake()
    {
        // 싱글톤 패턴: 이미 Player 인스턴스가 있으면 새로 생성된 것을 파괴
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
    }
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.gravityScale = 0;
        rb.freezeRotation = true;
        
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // 씬 전환 시 카메라가 Player를 따라가도록 설정
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // IntroScene에서는 Player 비활성화
        if (scene.name == "IntroScene")
        {
            gameObject.SetActive(false);
            return;
        }
        
        // 다른 씬에서는 Player 활성화
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }
        
        // 새 씬이 로드되면 카메라가 Player를 따라가도록 설정
        CameraFollow cameraFollow = FindObjectOfType<CameraFollow>();
        if (cameraFollow != null)
        {
            cameraFollow.SetTarget(transform);
        }
    }
    
    void Update()
    {
        HandleInput();
        CheckForInteractables();
        HandleInteraction();
    }
    
    void FixedUpdate()
    {
        Move();
    }
    
    private void HandleInput()
    {
        if (!canMove)
        {
            moveInput = Vector2.zero;
            return;
        }
        
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
        
        // 대각선 이동 정규화
        if (moveInput.magnitude > 1f)
        {
            moveInput.Normalize();
        }
    }
    
    private void Move()
    {
        // 현재 속도 결정
        // LossManager의 속도 상실과 speedMul 모두 고려
        float speedMultiplier = speedMul;
        if (LossManager.Instance != null && LossManager.Instance.isSpeedLost)
        {
            speedMultiplier *= 0.3f; // 속도 상실 시 추가 감소
        }
        float currentMaxSpeed = moveSpeed * speedMultiplier;
        // 결정된 속도로 targetVelocity 계산
        Vector2 targetVelocity = moveInput * currentMaxSpeed;
        
        // 부드러운 가속/감속
        if (moveInput.magnitude > 0.1f)
        {
            currentVelocity = Vector2.MoveTowards(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);
        }
        else
        {
            currentVelocity = Vector2.MoveTowards(currentVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
        }
        
        rb.velocity = currentVelocity;
        
        // 애니메이션 업데이트
        UpdateAnimation();
    }
    
    private void UpdateAnimation()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", currentVelocity.magnitude);
            animator.SetFloat("Horizontal", moveInput.x);
            animator.SetFloat("Vertical", moveInput.y);
        }
        
        // 스프라이트 방향 전환
        if (spriteRenderer != null && moveInput.x != 0)
        {
            spriteRenderer.flipX = moveInput.x < 0;
        }
    }
    
    private void CheckForInteractables()
    {
        // 대화 중이면 상호작용 오브젝트 검사하지 않음
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsInDialogue())
        {
            // 대화 중에는 상호작용 오브젝트 초기화
            currentInteractable = null;
            return;
        }
        
        // 미니게임 진행 중이면 상호작용 오브젝트 검사하지 않음
        if (StabilizationDevice.IsMinigameActive)
        {
            // 미니게임 중에는 상호작용 오브젝트 초기화
            currentInteractable = null;
            return;
        }
        
        Collider2D[] colliders;
        
        // LayerMask가 0이면 모든 레이어 검사 (설정되지 않은 경우 대비)
        if (interactableLayer.value == 0)
        {
            colliders = Physics2D.OverlapCircleAll(transform.position, interactionRange);
        }
        else
        {
            colliders = Physics2D.OverlapCircleAll(transform.position, interactionRange, interactableLayer);
        }
        
        Interactable nearestInteractable = null;
        float nearestDistance = float.MaxValue;
        
        foreach (Collider2D col in colliders)
        {
            Interactable interactable = col.GetComponent<Interactable>();
            if (interactable != null)
            {
                if (interactable.CanInteract())
                {
                    float distance = Vector2.Distance(transform.position, col.transform.position);
                    if (distance < nearestDistance)
                    {
                        nearestDistance = distance;
                        nearestInteractable = interactable;
                    }
                }
            }
        }
        
        // 현재 상호작용 오브젝트 업데이트
        currentInteractable = nearestInteractable;
    }
    
    private void HandleInteraction()
    {
        // 대화 상실
        if (LossManager.Instance != null && LossManager.Instance.isDialogueLost)
        {
            Debug.Log("대화 능력을 상실하여 상호작용할 수 없습니다.");
            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
        {
            // 대화 중이면 대화 진행
            if (DialogueManager.Instance != null && DialogueManager.Instance.IsInDialogue())
            {
                // DialogueManager에서 처리하도록 함
                return;
            }
            
            // 미니게임 진행 중이면 상호작용 차단
            if (StabilizationDevice.IsMinigameActive)
            {
                return;
            }
            
            if (currentInteractable != null)
            {
                if (currentInteractable.CanInteract())
                {
                    Debug.Log($"[PlayerController] {currentInteractable.gameObject.name}와 상호작용 시작");
                    currentInteractable.Interact(this);
                }
                else
                {
                    Debug.LogWarning($"[PlayerController] {currentInteractable.gameObject.name}는 현재 상호작용할 수 없습니다. CanInteract: {currentInteractable.CanInteract()}");
                }
            }
            else
            {
                Debug.LogWarning("[PlayerController] 상호작용 가능한 오브젝트가 없습니다.");
            }
        }
    }
    
    public void SetCanMove(bool value)
    {
        canMove = value;
        if (!value)
        {
            moveInput = Vector2.zero;
            currentVelocity = Vector2.zero;
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
            }
        }
    }
    
    public bool GetCanMove()
    {
        return canMove;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }

    public void SetSpeedMultiplier(float multiple){
        speedMul = Mathf.Clamp(multiple, 0.05f, 1f); //정지하거나 빨라지지 않게 
    }

    public void ResetSpeedMultiplier(){
        speedMul = 1f; 
    }
}

