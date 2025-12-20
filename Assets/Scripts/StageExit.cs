using UnityEngine;

/// <summary>
/// 스테이지 출구 오브젝트
/// Player가 상호작용하면 다음 스테이지로 이동
/// </summary>
public class StageExit : Interactable
{
    [Header("출구 설정")]
    [SerializeField] private string exitName = "출구";
    [SerializeField] private string exitMessage = "다음 지역으로 이동합니다...";
    
    [Header("확인 다이얼로그 (선택사항)")]
    [SerializeField] private bool useConfirmation = false;
    [SerializeField] private string confirmationMessage = "다음 지역으로 이동하시겠습니까?";
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        Debug.Log($"[StageExit] {exitName}: {exitMessage}");
        
        if (useConfirmation)
        {
            // 확인 다이얼로그가 있으면 여기서 처리 가능
            // 지금은 바로 이동
            ProceedToNextStage();
        }
        else
        {
            ProceedToNextStage();
        }
    }
    
    private void ProceedToNextStage()
    {
        if (StageManager.Instance != null)
        {
            StageManager.Instance.ProceedNext();
        }
        else
        {
            Debug.LogError("[StageExit] StageManager를 찾을 수 없습니다.");
        }
    }
    
    // Gizmos로 상호작용 범위 표시
    void OnDrawGizmosSelected()
    {
        if (GetComponent<Collider2D>() == null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, 1f);
        }
    }
}

