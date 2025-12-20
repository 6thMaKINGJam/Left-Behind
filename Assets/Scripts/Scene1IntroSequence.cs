using System.Collections;
using UnityEngine;

/// <summary>
/// Scene1 시작 시 카메라가 맵 전체를 훑으며 독백을 표시하는 인트로 시퀀스
/// </summary>
public class Scene1IntroSequence : MonoBehaviour
{
    [Header("시퀀스 설정")]
    [SerializeField] private float cameraPanDuration = 8f; // 카메라가 맵을 훑는 시간
    [SerializeField] private float dialogueShowDelay = 1f; // 카메라 이동 시작 후 대화 표시까지의 지연 시간
    [SerializeField] private float dialogueDuration = 5f; // 대화가 표시되는 시간
    
    [Header("카메라 이동 경로")]
    [SerializeField] private int panPoints = 4; // 카메라가 이동할 지점 수
    
    [Header("독백 UI (Scene1 전용)")]
    [SerializeField] private MonologueUI monologueUI; // Inspector에서 할당
    
    private Camera mainCamera;
    private CameraFollow cameraFollow;
    private SceneCameraBounds sceneBounds;
    private bool isSequenceActive = false;
    
    private void Start()
    {
        // Scene1에서만 실행
        if (StageManager.Instance != null && StageManager.Instance.GetCurrentStageNumber() == 1)
        {
            StartCoroutine(StartSequenceAfterDelay());
        }
    }
    
    private IEnumerator StartSequenceAfterDelay()
    {
        // 씬이 완전히 로드될 때까지 대기
        yield return new WaitForSeconds(0.5f);
        
        // 필요한 컴포넌트 찾기
        if (!FindComponents())
        {
            Debug.LogWarning("[Scene1IntroSequence] 필요한 컴포넌트를 찾을 수 없습니다. 시퀀스를 건너뜁니다.");
            yield break;
        }
        
        // 시퀀스 시작
        StartCoroutine(IntroSequence());
    }
    
    private bool FindComponents()
    {
        // MainCamera 찾기
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
        }
        
        if (mainCamera == null)
        {
            Debug.LogError("[Scene1IntroSequence] MainCamera를 찾을 수 없습니다.");
            return false;
        }
        
        // CameraFollow 찾기
        cameraFollow = mainCamera.GetComponent<CameraFollow>();
        if (cameraFollow == null)
        {
            Debug.LogError("[Scene1IntroSequence] CameraFollow를 찾을 수 없습니다.");
            return false;
        }
        
        // SceneCameraBounds 찾기
        sceneBounds = FindObjectOfType<SceneCameraBounds>();
        if (sceneBounds == null)
        {
            Debug.LogWarning("[Scene1IntroSequence] SceneCameraBounds를 찾을 수 없습니다. 기본 경계를 사용합니다.");
        }
        
        // MonologueUI 찾기 (Inspector에서 할당되지 않았으면 자동으로 찾기)
        if (monologueUI == null)
        {
            monologueUI = FindObjectOfType<MonologueUI>();
            if (monologueUI == null)
            {
                Debug.LogWarning("[Scene1IntroSequence] MonologueUI를 찾을 수 없습니다. Inspector에서 할당하거나 씬에 MonologueUI가 있는지 확인하세요.");
            }
        }
        
        return true;
    }
    
    private IEnumerator IntroSequence()
    {
        isSequenceActive = true;
        
        // 플레이어 이동 및 상호작용 비활성화
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(false);
            PlayerController.Instance.SetCanInteract(false);
            Debug.Log("[Scene1IntroSequence] 플레이어 이동 및 상호작용 비활성화");
        }
        
        // 카메라 경계 가져오기
        var bounds = sceneBounds != null ? sceneBounds.GetBounds() : (useBounds: false, minX: -20f, maxX: 20f, minY: -20f, maxY: 20f);
        
        if (!bounds.useBounds)
        {
            Debug.LogWarning("[Scene1IntroSequence] 카메라 경계가 설정되지 않았습니다. 시퀀스를 건너뜁니다.");
            EndSequence();
            yield break;
        }
        
        // 카메라가 플레이어를 따라가지 않도록 CameraFollow 비활성화
        bool cameraFollowWasEnabled = false;
        if (cameraFollow != null)
        {
            cameraFollowWasEnabled = cameraFollow.enabled;
            cameraFollow.enabled = false;
        }
        
        // 카메라 이동 경로 생성
        Vector3[] panPoints = GeneratePanPoints(bounds);
        
        // 카메라가 경로를 따라 이동하면서 독백 표시
        // 카메라 이동과 독백을 동시에 진행
        StartCoroutine(ShowMonologueDuringPan());
        yield return StartCoroutine(PanCameraAlongPath(panPoints, cameraPanDuration));
        
        // 독백이 끝날 때까지 대기
        if (monologueUI != null)
        {
            while (monologueUI.IsTyping())
            {
                yield return null;
            }
            yield return new WaitForSeconds(dialogueDuration);
            
            // 페이드 아웃 시작
            monologueUI.HideMonologue();
            
            // 페이드 아웃이 완료될 때까지 대기
            while (monologueUI.IsFadingOut())
            {
                yield return null;
            }
        }
        else
        {
            // MonologueUI가 없으면 대화 시간만큼 대기
            yield return new WaitForSeconds(dialogueShowDelay + dialogueDuration);
        }
        
        // 시퀀스 종료
        EndSequence();
        
        // CameraFollow 복원 및 플레이어 추적 재개
        if (cameraFollow != null)
        {
            cameraFollow.enabled = cameraFollowWasEnabled;
            if (PlayerController.Instance != null)
            {
                cameraFollow.SetTarget(PlayerController.Instance.transform);
            }
        }
    }
    
    private Vector3[] GeneratePanPoints((bool useBounds, float minX, float maxX, float minY, float maxY) bounds)
    {
        Vector3[] points = new Vector3[panPoints];
        
        // 맵의 주요 지점들을 선택 (좌하단 -> 우하단 -> 우상단 -> 좌상단 -> 중앙)
        float centerX = (bounds.minX + bounds.maxX) / 2f;
        float centerY = (bounds.minY + bounds.maxY) / 2f;
        
        switch (panPoints)
        {
            case 4:
                points[0] = new Vector3(bounds.minX, bounds.minY, mainCamera.transform.position.z);
                points[1] = new Vector3(bounds.maxX, bounds.minY, mainCamera.transform.position.z);
                points[2] = new Vector3(bounds.maxX, bounds.maxY, mainCamera.transform.position.z);
                points[3] = new Vector3(bounds.minX, bounds.maxY, mainCamera.transform.position.z);
                break;
            case 5:
                points[0] = new Vector3(bounds.minX, bounds.minY, mainCamera.transform.position.z);
                points[1] = new Vector3(bounds.maxX, bounds.minY, mainCamera.transform.position.z);
                points[2] = new Vector3(bounds.maxX, bounds.maxY, mainCamera.transform.position.z);
                points[3] = new Vector3(bounds.minX, bounds.maxY, mainCamera.transform.position.z);
                points[4] = new Vector3(centerX, centerY, mainCamera.transform.position.z);
                break;
            default:
                // 기본: 중앙으로 시작해서 각 모서리를 순회
                points[0] = new Vector3(centerX, centerY, mainCamera.transform.position.z);
                points[1] = new Vector3(bounds.minX, bounds.minY, mainCamera.transform.position.z);
                points[2] = new Vector3(bounds.maxX, bounds.maxY, mainCamera.transform.position.z);
                points[3] = new Vector3(centerX, centerY, mainCamera.transform.position.z);
                break;
        }
        
        return points;
    }
    
    private IEnumerator PanCameraAlongPath(Vector3[] points, float duration)
    {
        if (points == null || points.Length == 0)
        {
            yield break;
        }
        
        float timePerPoint = duration / points.Length;
        
        for (int i = 0; i < points.Length; i++)
        {
            Vector3 startPos = mainCamera.transform.position;
            Vector3 targetPos = points[i];
            
            float elapsed = 0f;
            while (elapsed < timePerPoint)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / timePerPoint;
                // 부드러운 이동을 위한 easing
                t = Mathf.SmoothStep(0f, 1f, t);
                
                mainCamera.transform.position = Vector3.Lerp(startPos, targetPos, t);
                yield return null;
            }
            
            mainCamera.transform.position = targetPos;
        }
    }
    
    private System.Collections.IEnumerator ShowMonologueDuringPan()
    {
        yield return new WaitForSeconds(dialogueShowDelay);
        
        if (monologueUI != null)
        {
            string monologue = "세계 최고의 보물이 사라진 뒤,\n이 세계는 무너지지 않았다.\n대신, 멈췄다.\n더 이상 잃을 것도,\n더 이상 바랄 것도 없는 상태로.";
            monologueUI.ShowMonologue(monologue);
        }
    }
    
    private void EndSequence()
    {
        isSequenceActive = false;
        
        // 플레이어 이동 및 상호작용 활성화
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(true);
            PlayerController.Instance.SetCanInteract(true);
            Debug.Log("[Scene1IntroSequence] 플레이어 이동 및 상호작용 활성화");
        }
    }
    
    public bool IsSequenceActive()
    {
        return isSequenceActive;
    }
}

