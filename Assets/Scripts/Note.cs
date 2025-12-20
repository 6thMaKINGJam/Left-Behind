using UnityEngine;

/// <summary>
/// Scene1의 도서관에서 발견할 수 있는 쪽지 오브젝트
/// 상호작용 시 StageManager에 플래그를 설정하여 StageExit 통과 가능하게 함
/// </summary>
public class Note : InteractableObject
{
    [Header("쪽지 설정")]
    [SerializeField] private string noteName = "쪽지";
    [SerializeField] private string[] noteDialogueLines = { 
        "보물이 사라지며 세계가 멈췄다는 기록이 있다...",
        "이 쪽지를 획득해야만 마을 경계 밖으로 나갈 수 있을 것 같다."
    };
    
    [Header("NPC 초상화 (선택사항)")]
    [SerializeField] private Sprite notePortrait;
    [SerializeField] private bool showPortrait = false;
    
    private bool hasBeenInteracted = false;
    
    protected override void OnInteract()
    {
        if (hasBeenInteracted)
        {
            return;
        }
        
        hasBeenInteracted = true;
        
        // StageManager에 Note 상호작용 완료 플래그 설정
        if (StageManager.Instance != null)
        {
            StageManager.Instance.SetNoteInteractedInScene1(true);
            Debug.Log("[Note] 쪽지 상호작용 완료. StageManager에 플래그 설정됨.");
        }
        else
        {
            Debug.LogWarning("[Note] StageManager를 찾을 수 없습니다.");
        }
        
        // 대화 표시 (선택사항)
        if (DialogueManager.Instance != null && noteDialogueLines != null && noteDialogueLines.Length > 0)
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                DialogueManager.Instance.StartDialogue(
                    noteDialogueLines,
                    noteName,
                    notePortrait,
                    showPortrait,
                    player,
                    null
                );
            }
        }
    }
    
    public override bool CanInteract()
    {
        return base.CanInteract() && !hasBeenInteracted;
    }
}

