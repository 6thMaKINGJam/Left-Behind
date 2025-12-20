using UnityEngine;

public class NPC : Interactable
{
    [Header("NPC 설정")]
    [SerializeField] private string npcName = "NPC";
    [SerializeField] private string[] dialogueLines = { "안녕하세요!", "좋은 하루 되세요!" };
    
    [Header("NPC 초상화 (선택사항)")]
    [SerializeField] private Sprite npcPortrait;
    [SerializeField] private bool showPortrait = true; // 초상화 표시 여부
    
    private int currentDialogueIndex = 0;
    private bool isInDialogue = false;
    private PlayerController currentPlayer;
    
    public override void Interact(PlayerController player)
    {
        Debug.Log($"[NPC] Interact 호출됨 - {npcName}, CanInteract: {CanInteract()}, isInDialogue: {isInDialogue}");
        
        if (!CanInteract())
        {
            Debug.LogWarning($"[NPC] {npcName}: 상호작용할 수 없습니다.");
            return;
        }
        
        // 이미 대화 중이면 무시 (DialogueManager가 처리)
        if (isInDialogue)
        {
            return;
        }
        
        currentPlayer = player;
        StartDialogue();
    }
    
    private void StartDialogue()
    {
        isInDialogue = true;
        currentDialogueIndex = 0;
        
        // DialogueManager를 통해 대화 시작
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(dialogueLines, npcName, npcPortrait, showPortrait, currentPlayer, this);
        }
        else
        {
            Debug.LogWarning("DialogueManager를 찾을 수 없습니다. 씬에 DialogueManager가 있는지 확인하세요.");
            // 폴백: 콘솔에 출력
            ShowDialogue();
        }
    }
    
    // DialogueManager에서 대화 종료 시 호출
    public void OnDialogueEnded()
    {
        isInDialogue = false;
        currentDialogueIndex = 0;
        currentPlayer = null;
    }
    
    private void ShowDialogue()
    {
        if (currentDialogueIndex < dialogueLines.Length)
        {
            string dialogue = dialogueLines[currentDialogueIndex];
            Debug.Log($"[{npcName}]: {dialogue}");
        }
    }
    
    public override bool CanInteract()
    {
        // DialogueManager가 대화 중이면 이 NPC와의 대화인지 확인
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsInDialogue())
        {
            return isInDialogue; // 현재 대화 중인 NPC만 상호작용 가능
        }
        
        return base.CanInteract() && !isInDialogue;
    }
    
    // Update()에서 대화 진행을 처리하지 않음
    // DialogueManager와 PlayerController에서 처리하도록 함
    
    /// <summary>
    /// 초상화 표시 여부 가져오기
    /// </summary>
    public bool GetShowPortrait()
    {
        return showPortrait;
    }
}

