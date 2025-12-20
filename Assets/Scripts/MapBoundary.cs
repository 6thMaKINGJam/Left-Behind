using UnityEngine;
using System.Collections;

/// <summary>
/// 맵 경계 이탈 방지 시스템
/// 씬의 가장자리에 배치된 Collider2D와 충돌 시 플레이어를 맵 중앙으로 이동시킴
/// </summary>
public class MapBoundary : MonoBehaviour
{
    [Header("맵 설정")]
    [SerializeField] private Vector2 mapCenter = Vector2.zero; // 맵 중앙 위치
    [SerializeField] private bool autoCalculateCenter = true; // 자동으로 맵 중앙 계산
    
    [Header("글리치 효과 설정")]
    [SerializeField] private float glitchDuration = 0.5f; // 글리치 효과 지속 시간
    [SerializeField] private float cameraShakeIntensity = 0.3f; // 카메라 쉐이크 강도
    [SerializeField] private float cameraShakeDuration = 0.3f; // 카메라 쉐이크 지속 시간
    
    [Header("이동 설정")]
    [SerializeField] private float teleportDelay = 0.2f; // 텔레포트 지연 시간 (글리치 효과 후)
    [SerializeField] private bool disablePlayerMovementDuringGlitch = true; // 글리치 중 플레이어 이동 비활성화
    
    private bool isProcessing = false; // 현재 처리 중인지
    
    void Start()
    {
        // 자동으로 맵 중앙 계산
        if (autoCalculateCenter)
        {
            CalculateMapCenter();
        }
        
        // Collider2D가 없으면 추가
        Collider2D col = GetComponent<Collider2D>();
        if (col == null)
        {
            BoxCollider2D boxCollider = gameObject.AddComponent<BoxCollider2D>();
            boxCollider.isTrigger = true;
            Debug.LogWarning("[MapBoundary] Collider2D가 없어서 자동으로 추가했습니다. 씬에서 크기와 위치를 설정해주세요.");
        }
        else
        {
            // Trigger로 설정
            col.isTrigger = true;
        }
    }
    
    /// <summary>
    /// 씬의 모든 MapBoundary를 찾아서 맵 중앙을 계산
    /// </summary>
    private void CalculateMapCenter()
    {
        MapBoundary[] boundaries = FindObjectsOfType<MapBoundary>();
        
        if (boundaries.Length == 0)
        {
            mapCenter = Vector2.zero;
            return;
        }
        
        // 모든 경계의 중심점 계산
        Vector2 sum = Vector2.zero;
        foreach (MapBoundary boundary in boundaries)
        {
            sum += (Vector2)boundary.transform.position;
        }
        
        mapCenter = sum / boundaries.Length;
        
        // 또는 카메라의 위치를 기준으로 할 수도 있음
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mapCenter = mainCamera.transform.position;
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // 이미 처리 중이면 무시
        if (isProcessing)
        {
            return;
        }
        
        // Player만 감지
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            StartCoroutine(HandleBoundaryCollision(player));
        }
    }
    
    /// <summary>
    /// 경계 충돌 처리 코루틴
    /// </summary>
    private IEnumerator HandleBoundaryCollision(PlayerController player)
    {
        isProcessing = true;
        
        // 플레이어 이동 비활성화
        if (disablePlayerMovementDuringGlitch && player != null)
        {
            player.SetCanMove(false);
        }
        
        // 글리치 효과 시작
        StartGlitchEffect();
        
        // 글리치 효과 대기
        yield return new WaitForSeconds(glitchDuration);
        
        // 텔레포트 지연
        yield return new WaitForSeconds(teleportDelay);
        
        // 플레이어를 맵 중앙으로 이동
        if (player != null)
        {
            TeleportPlayerToCenter(player);
        }
        
        // 플레이어 이동 재개
        if (disablePlayerMovementDuringGlitch && player != null)
        {
            yield return new WaitForSeconds(0.1f); // 짧은 대기 후 이동 재개
            player.SetCanMove(true);
        }
        
        isProcessing = false;
    }
    
    /// <summary>
    /// 글리치 효과 시작 (모든 효과를 동시에 시작)
    /// </summary>
    private void StartGlitchEffect()
    {
        // 모든 효과를 동시에 시작 (순차 호출이지만 모두 즉시 시작됨)
        
        // 1. 카메라 쉐이크 (화면 흔들림)
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(cameraShakeDuration, cameraShakeIntensity);
        }
        
        // 2. 화면 깨짐 효과 (ScreenGlitchEffect의 화면 흔들림은 비활성화하고 카메라 쉐이크만 사용)
        if (ScreenGlitchEffect.Instance != null)
        {
            // ScreenGlitchEffect의 화면 흔들림을 비활성화하고 색상/노이즈 효과만 사용
            ScreenGlitchEffect.Instance.TriggerGlitch(glitchDuration);
        }
        
        // 3. 노이즈 UI 효과 (화면 전체 노이즈 이미지)
        if (GlitchUI.Instance != null)
        {
            GlitchUI.Instance.ShowGlitch(glitchDuration);
        }
        
        Debug.Log("[MapBoundary] 맵 경계 이탈 감지! 글리치 효과 발생 (동시 실행)");
    }
    
    /// <summary>
    /// 플레이어를 맵 중앙으로 텔레포트
    /// </summary>
    private void TeleportPlayerToCenter(PlayerController player)
    {
        if (player == null) return;
        
        // Rigidbody2D가 있으면 velocity 초기화
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
        
        // 플레이어 위치를 맵 중앙으로 이동
        player.transform.position = mapCenter;
        
        Debug.Log($"[MapBoundary] 플레이어를 맵 중앙({mapCenter})으로 이동시켰습니다.");
    }
    
    /// <summary>
    /// 맵 중앙 위치 설정 (외부에서 호출 가능)
    /// </summary>
    public void SetMapCenter(Vector2 center)
    {
        mapCenter = center;
        autoCalculateCenter = false;
    }
    
    /// <summary>
    /// 맵 중앙 위치 가져오기
    /// </summary>
    public Vector2 GetMapCenter()
    {
        return mapCenter;
    }
    
    void OnDrawGizmosSelected()
    {
        // 맵 중앙 위치 표시
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(mapCenter, 0.5f);
        
        // 경계 표시
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Gizmos.color = Color.yellow;
            Bounds bounds = col.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}

