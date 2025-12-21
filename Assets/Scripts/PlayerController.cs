using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; 

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    
    [Header("이동 설정")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gridSize = 1f; // 한 칸의 크기
    
    private Vector2 moveInput;
    private bool isMoving = false; // 현재 이동 중인지 확인


    
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float speedMul = 1f; 
    
    [Header("상호작용 설정")]
    [SerializeField] private float interactionRange = 1f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask obstacleLayer; // 장애물 레이어 추가
    
    private Interactable currentInteractable;
    private bool canMove = true;
    private bool canInteract = true;
    
    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
    }
    
   void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.freezeRotation = true;
            rb.isKinematic = true;
        }
        else
        {
            Debug.LogError("[PlayerController] Rigidbody2D를 찾을 수 없습니다!");
        }

        if (animator == null)
        {
            Debug.LogWarning("[PlayerController] Animator를 찾을 수 없습니다. 애니메이션이 작동하지 않을 수 있습니다.");
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void Update()
    {
      
    // 현재 씬이 Scene5라면 일반적인 조작을 완전히 차단
    if (SceneManager.GetActiveScene().name == "Scene5")
    {
        isMoving = false; // 이동 상태 강제 초기화
        if (animator != null) animator.SetBool("Walking", false);
        return; 
    }

    if (!isMoving && canMove)
    {
        HandleInput();
    }
    
    CheckForInteractables();
    HandleInteraction();
    }
    
    
   
    
    private void HandleInput()
    {
        // 입력 처리
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        moveInput.x = horizontal;
        moveInput.y = vertical;

        // 대각선 이동 방지
        if (moveInput.x != 0) moveInput.y = 0;

        if (moveInput != Vector2.zero)
        {
            // 1. 방향값은 입력 즉시 업데이트 (애니메이션용)
            if (animator != null)
            {
                animator.SetFloat("DirX", moveInput.x); 
                animator.SetFloat("DirY", moveInput.y);
            }

            // 이동할 목표 지점 계산
            Vector3 targetPos = transform.position;
            targetPos.x += moveInput.x * gridSize;
            targetPos.y += moveInput.y * gridSize;

            // 장애물이 없는지 확인 후 이동 시작
            if (IsWalkable(targetPos))
            {
                StartCoroutine(MoveRoutine(targetPos));
            }
            else
            {
                Debug.Log($"[PlayerController] 이동 불가능한 위치: {targetPos}");
            }
        }
  
    }
    // 벽이나 장애물이 있는지 체크
    private bool IsWalkable(Vector3 targetPos)
    {
        // obstacleLayer가 설정되지 않았으면 항상 true (장애물 체크 안 함)
        if (obstacleLayer.value == 0)
        {
            return true;
        }

        // 원형 레이캐스트 등으로 앞길이 막혔는지 확인
        Collider2D obstacle = Physics2D.OverlapCircle(targetPos, 0.2f, obstacleLayer);
        if (obstacle != null)
        {
            return false;
        }
        return true;
    }

   
    private IEnumerator MoveRoutine(Vector3 targetPos)
    {
        isMoving = true;
        
        // 애니메이션 시작
        if (animator != null)
        {
            animator.SetBool("Walking", true);
        }

        int steps = 4; 
        Vector3 startPos = transform.position;

        for (int i = 1; i <= steps; i++)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, (float)i / steps);
            yield return new WaitForSeconds(0.1f / (moveSpeed * speedMul));
        }

        transform.position = targetPos;
        isMoving = false;
        
        // 애니메이션 종료
        if (animator != null)
        {
            animator.SetBool("Walking", false);
        }
    }
    
    
    
    private void CheckForInteractables()
    {
        // 상호작용이 비활성화되어 있으면 검사하지 않음
        if (!canInteract)
        {
            currentInteractable = null;
            return;
        }
        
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
        // 상호작용이 비활성화되어 있으면 처리하지 않음
        if (!canInteract)
        {
            return;
        }
        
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
        if (!value) isMoving = false;
    }
    
    public void SetCanInteract(bool value)
    {
        canInteract = value;
        if (!value) currentInteractable = null; // 상호작용 비활성화 시 현재 상호작용 오브젝트 초기화
    }
    
    // 속도 조절 함수 유지
    public void SetSpeedMultiplier(float multiple) => speedMul = Mathf.Clamp(multiple, 0.05f, 1f);
    public void ResetSpeedMultiplier() => speedMul = 1f;
    
    /// <summary>
    /// 현재 이동 방향 반환 (정규화된 Vector2)
    /// </summary>
    public Vector2 GetMoveDirection()
    {
        return moveInput;
    }
    
    /// <summary>
    /// 현재 이동 중인지 확인
    /// </summary>
    public bool IsMoving()
    {
        return isMoving;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
        // IntroScene에서는 Player 비활성화
        if (scene.name == "IntroScene")
        {
            gameObject.SetActive(false);
            return;
        }
        
        // 씬 전환 시 플레이어 위치를 (0, 0)으로 초기화
        transform.position = new Vector3(0, 0, transform.position.z);
        
        // 이동 상태 초기화
        isMoving = false;
        moveInput = Vector2.zero;
        
        // 애니메이션 상태 초기화
        if (animator != null)
        {
            animator.SetBool("Walking", false);
        }
        
        // ClimbingGame에서 Start()로 직접 제어하므로 자동 활성화 로직 제거
        
        // 새 씬이 로드되면 카메라가 Player를 따라가도록 설정
        CameraFollow cameraFollow = FindObjectOfType<CameraFollow>();
        if (cameraFollow != null)
        {
            cameraFollow.SetTarget(transform);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
   
}
