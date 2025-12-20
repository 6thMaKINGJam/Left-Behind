using UnityEngine;

/// <summary>
/// 스테이지 출구 오브젝트
/// Player가 상호작용하면 다음 스테이지로 이동
/// StabilizationDevice 미니게임을 클리어해야 통과 가능
/// </summary>
public class StageExit : Interactable
{
    [Header("출구 설정")]
    [SerializeField] private string exitName = "출구";
    [SerializeField] private string exitMessage = "다음 지역으로 이동합니다...";
    
    [Header("확인 다이얼로그 (선택사항)")]
    [SerializeField] private bool useConfirmation = false;
    [SerializeField] private string confirmationMessage = "다음 지역으로 이동하시겠습니까?";
    
    [Header("안정화 장치 체크 메시지")]
    [SerializeField] private string deviceNotClearedMessage = "안정화 장치를 해제해야 나아갈 수 있다.";
    
    [Header("Note 체크 메시지 (Scene1 전용)")]
    [SerializeField] private string noteNotInteractedMessage = "쪽지를 확인해야 나아갈 수 있다.";
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        Debug.Log($"[StageExit] {exitName}: {exitMessage}");
        
        // Scene1인지 확인
        bool isScene1 = StageManager.Instance != null && StageManager.Instance.GetCurrentStageIndex() == 0;
        
        if (isScene1)
        {
            // Scene1에서는 Note 상호작용 완료 여부 확인
            if (StageManager.Instance != null && !StageManager.Instance.IsNoteInteractedInScene1())
            {
                Debug.Log("[StageExit] Scene1: 쪽지를 먼저 확인해야 합니다.");
                
                // 팝업 메시지 표시
                if (MinigamePopup.Instance != null)
                {
                    MinigamePopup.Instance.ShowFailure(noteNotInteractedMessage);
                }
                else if (DialogueManager.Instance != null)
                {
                    // DialogueManager를 통한 메시지 표시 (대화 스타일)
                    DialogueManager.Instance.StartDialogue(
                        new string[] { noteNotInteractedMessage },
                        "시스템",
                        null,
                        false,
                        player
                    );
                }
                else
                {
                    Debug.LogWarning($"[StageExit] {noteNotInteractedMessage}");
                }
                return;
            }
        }
        else
        {
            // Scene1이 아닌 경우 StabilizationDevice 체크
            StabilizationDevice device = FindObjectOfType<StabilizationDevice>();
            
            // StabilizationDevice가 있고 아직 클리어하지 않은 경우
            if (device != null && !device.IsCleared())
            {
                Debug.Log("[StageExit] 안정화 장치를 먼저 해제해야 합니다.");
                
                // 팝업 메시지 표시
                if (MinigamePopup.Instance != null)
                {
                    MinigamePopup.Instance.ShowFailure(deviceNotClearedMessage);
                }
                else if (DialogueManager.Instance != null)
                {
                    // DialogueManager를 통한 메시지 표시 (대화 스타일)
                    DialogueManager.Instance.StartDialogue(
                        new string[] { deviceNotClearedMessage },
                        "시스템",
                        null,
                        false,
                        player
                    );
                }
                else
                {
                    Debug.LogWarning($"[StageExit] {deviceNotClearedMessage}");
                }
                return;
            }
        }
        
        // 조건을 만족한 경우 다음 스테이지로 이동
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

