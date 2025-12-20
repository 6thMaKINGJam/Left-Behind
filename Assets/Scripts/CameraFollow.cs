using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("추적 설정")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
    [SerializeField] private bool autoFindPlayer = true; // 자동으로 Player 찾기
    
    [Header("경계 설정 (선택사항)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX, maxX, minY, maxY;
    
    void Start()
    {
        // target이 설정되지 않았고 자동 찾기가 활성화되어 있으면 Player 찾기
        if (target == null && autoFindPlayer)
        {
            if (PlayerController.Instance != null)
            {
                target = PlayerController.Instance.transform;
            }
            else
            {
                // Instance가 아직 없으면 직접 찾기
                PlayerController player = FindObjectOfType<PlayerController>();
                if (player != null)
                {
                    target = player.transform;
                }
            }
        }
    }
    
    void LateUpdate()
    {
        if (target == null)
        {
            // 타겟이 null이면 카메라를 움직이지 않음
            return;
        }
        
        // 타겟이 비활성화되어 있으면 카메라를 움직이지 않음
        if (!target.gameObject.activeInHierarchy)
        {
            return;
        }
        
        // 플레이어를 화면 중앙에 두기 위해 offset 적용 (기본값: (0, 0, -10))
        Vector3 desiredPosition = target.position + offset;
        
        // 경계 제한 적용 (선택사항)
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        
        // 딜레이 없이 즉시 이동 (플레이어를 항상 화면 중앙에)
        transform.position = desiredPosition;
    }
    
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    
    /// <summary>
    /// 카메라 경계를 설정합니다. 씬마다 다른 bounds를 적용할 때 사용합니다.
    /// </summary>
    /// <param name="useBounds">경계 사용 여부</param>
    /// <param name="minX">최소 X 좌표</param>
    /// <param name="maxX">최대 X 좌표</param>
    /// <param name="minY">최소 Y 좌표</param>
    /// <param name="maxY">최대 Y 좌표</param>
    public void SetBounds(bool useBounds, float minX, float maxX, float minY, float maxY)
    {
        this.useBounds = useBounds;
        this.minX = minX;
        this.maxX = maxX;
        this.minY = minY;
        this.maxY = maxY;
    }
    
    /// <summary>
    /// 현재 카메라 경계 설정을 가져옵니다.
    /// </summary>
    public (bool useBounds, float minX, float maxX, float minY, float maxY) GetBounds()
    {
        return (useBounds, minX, maxX, minY, maxY);
    }
}

