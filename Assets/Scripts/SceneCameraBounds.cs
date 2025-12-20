using UnityEngine;

/// <summary>
/// 각 씬에 배치하여 해당 씬의 카메라 경계를 정의하는 컴포넌트입니다.
/// 씬이 로드될 때 StageManager가 이 컴포넌트를 찾아서 MainCamera의 CameraFollow에 적용합니다.
/// </summary>
public class SceneCameraBounds : MonoBehaviour
{
    [Header("카메라 경계 설정")]
    [Tooltip("이 씬에서 카메라 경계를 사용할지 여부")]
    [SerializeField] private bool useBounds = true;
    
    [Tooltip("카메라가 이동할 수 있는 최소 X 좌표")]
    [SerializeField] private float minX = -10f;
    
    [Tooltip("카메라가 이동할 수 있는 최대 X 좌표")]
    [SerializeField] private float maxX = 10f;
    
    [Tooltip("카메라가 이동할 수 있는 최소 Y 좌표")]
    [SerializeField] private float minY = -10f;
    
    [Tooltip("카메라가 이동할 수 있는 최대 Y 좌표")]
    [SerializeField] private float maxY = 10f;
    
    /// <summary>
    /// 카메라 경계 설정을 가져옵니다.
    /// </summary>
    public (bool useBounds, float minX, float maxX, float minY, float maxY) GetBounds()
    {
        return (useBounds, minX, maxX, minY, maxY);
    }
    
    /// <summary>
    /// Inspector에서 값을 변경할 때 유효성을 검사합니다.
    /// </summary>
    private void OnValidate()
    {
        // min이 max보다 크면 자동으로 교정
        if (minX > maxX)
        {
            float temp = minX;
            minX = maxX;
            maxX = temp;
        }
        
        if (minY > maxY)
        {
            float temp = minY;
            minY = maxY;
            maxY = temp;
        }
    }
    
    /// <summary>
    /// Scene 뷰에서 경계를 시각적으로 표시합니다.
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minX + maxX) / 2f, (minY + maxY) / 2f, 0f);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}

