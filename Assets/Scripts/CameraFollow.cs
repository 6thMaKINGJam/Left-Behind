using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("추적 설정")]
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 0.125f;
    [SerializeField] private Vector3 offset = new Vector3(0, 0, -10);
    
    [Header("경계 설정 (선택사항)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private float minX, maxX, minY, maxY;
    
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
        
        Vector3 desiredPosition = target.position + offset;
        
        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }
        
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
    
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}

