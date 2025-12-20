using UnityEngine;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }
    
    [Header("대화 UI")]
    [SerializeField] private DialogueUI dialogueUI;
    [SerializeField] private DialogueUI_Simple dialogueUI_Simple; // TextMeshPro 없는 버전
    
    [Header("대화 중 플레이어 제어")]
    [SerializeField] private bool disablePlayerMovementDuringDialogue = true;
    
    [Header("대화 쿨다운")]
    [SerializeField] private float dialogueCooldown = 0.3f; // 대화 종료 후 재시작 방지 시간
    
    private PlayerController currentPlayer;
    private bool isInDialogue = false;
    private float lastDialogueEndTime = 0f;
    private NPC currentNPC; // 현재 대화 중인 NPC 추적
    private string[] currentDialogueLines; // 현재 대화 라인들
    private string currentSpeakerName; // 현재 화자 이름
    private Sprite currentPortrait; // 현재 초상화
    private bool currentShowPortrait = true; // 현재 초상화 표시 여부
    private int currentDialogueIndex = 0; // 현재 대화 인덱스
    
    void Awake()
    {
        // 싱글톤 패턴
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        // DialogueUI 자동 찾기
        RefreshDialogueUI();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // PersistentScene에 UI가 있으면 씬 전환 시 재찾을 필요 없음
        // Inspector에서 설정되지 않았을 경우에만 재찾기
        if (dialogueUI == null && dialogueUI_Simple == null)
        {
            RefreshDialogueUI();
        }
    }

    private void RefreshDialogueUI()
    {
        // Inspector에서 설정되지 않은 경우에만 자동 찾기
        if (dialogueUI == null)
        {
            dialogueUI = FindObjectOfType<DialogueUI>();
        }
        
        if (dialogueUI == null && dialogueUI_Simple == null)
        {
            dialogueUI_Simple = FindObjectOfType<DialogueUI_Simple>();
        }
        
        if (dialogueUI == null && dialogueUI_Simple == null)
        {
            Debug.LogWarning("[DialogueManager] DialogueUI 또는 DialogueUI_Simple을 찾을 수 없습니다. " +
                           "PersistentScene에 DialogueCanvas를 배치하거나 Inspector에서 직접 할당해주세요.");
        }
        else
        {
            Debug.Log("[DialogueManager] DialogueUI를 찾았습니다. " +
                     (dialogueUI != null ? dialogueUI.name : dialogueUI_Simple.name));
        }
    }
    
    public void StartDialogue(string[] dialogueLines, string speakerName, Sprite portrait = null, bool showPortrait = true, PlayerController player = null, NPC npc = null)
    {
        // 쿨다운 시간 확인
        if (Time.time < lastDialogueEndTime + dialogueCooldown)
        {
            Debug.Log("[DialogueManager] 대화 쿨다운 중입니다.");
            return;
        }
        
        if (dialogueLines == null || dialogueLines.Length == 0)
        {
            Debug.LogWarning("대화 내용이 비어있습니다.");
            return;
        }
        
        // 이미 대화 중이면 무시
        if (isInDialogue)
        {
            Debug.LogWarning("[DialogueManager] 이미 대화 중입니다.");
            return;
        }
        
        isInDialogue = true;
        currentPlayer = player;
        currentNPC = npc;
        currentDialogueLines = dialogueLines;
        currentSpeakerName = speakerName;
        currentPortrait = portrait;
        currentShowPortrait = showPortrait;
        currentDialogueIndex = 0;
        
        // 플레이어 이동 비활성화
        if (disablePlayerMovementDuringDialogue && currentPlayer != null)
        {
            currentPlayer.SetCanMove(false);
        }
        
        // 첫 번째 대화 표시
        ShowDialogueLine(0, dialogueLines, speakerName, portrait, showPortrait);
    }
    
    public void ContinueDialogue(int currentIndex, string[] dialogueLines, string speakerName, Sprite portrait = null, bool showPortrait = true)
    {
        // 타이핑 중이면 즉시 완료
        bool isTyping = false;
        if (dialogueUI != null && dialogueUI.IsTyping())
        {
            isTyping = true;
            dialogueUI.SkipTyping();
        }
        else if (dialogueUI_Simple != null && dialogueUI_Simple.IsTyping())
        {
            isTyping = true;
            dialogueUI_Simple.SkipTyping();
        }
        
        if (isTyping) return;
        
        int nextIndex = currentIndex + 1;
        
        if (nextIndex >= dialogueLines.Length)
        {
            EndDialogue();
        }
        else
        {
            ShowDialogueLine(nextIndex, dialogueLines, speakerName, portrait, showPortrait);
        }
    }
    
    // DialogueManager의 Update()에서 호출하는 대화 진행 메서드
    private void ContinueDialogueInternal()
    {
        if (!isInDialogue || currentDialogueLines == null) return;
        
        // 타이핑 중이면 즉시 완료
        bool isTyping = false;
        if (dialogueUI != null && dialogueUI.IsTyping())
        {
            isTyping = true;
            dialogueUI.SkipTyping();
        }
        else if (dialogueUI_Simple != null && dialogueUI_Simple.IsTyping())
        {
            isTyping = true;
            dialogueUI_Simple.SkipTyping();
        }
        
        if (isTyping) return;
        
        currentDialogueIndex++;
        
        if (currentDialogueIndex >= currentDialogueLines.Length)
        {
            EndDialogue();
        }
        else
        {
            ShowDialogueLine(currentDialogueIndex, currentDialogueLines, currentSpeakerName, currentPortrait, currentShowPortrait);
        }
    }
    
    private void ShowDialogueLine(int index, string[] dialogueLines, string speakerName, Sprite portrait, bool showPortrait = true)
    {
        if (index >= dialogueLines.Length) return;
        
        if (dialogueUI != null)
        {
            dialogueUI.ShowDialogue(speakerName, dialogueLines[index], portrait, showPortrait);
        }
        else if (dialogueUI_Simple != null)
        {
            dialogueUI_Simple.ShowDialogue(speakerName, dialogueLines[index], portrait, showPortrait);
        }
    }
    
    public void EndDialogue()
    {
        if (!isInDialogue) return; // 이미 종료된 경우 무시
        
        isInDialogue = false;
        
        // 대화 UI 숨김
        if (dialogueUI != null)
        {
            dialogueUI.HideDialogue();
        }
        else if (dialogueUI_Simple != null)
        {
            dialogueUI_Simple.HideDialogue();
        }
        
        // 플레이어 이동 재개
        if (disablePlayerMovementDuringDialogue && currentPlayer != null)
        {
            currentPlayer.SetCanMove(true);
        }
        
        // 쿨다운 시간 설정
        lastDialogueEndTime = Time.time;
        
        // NPC 상태 초기화
        if (currentNPC != null)
        {
            currentNPC.OnDialogueEnded();
            currentNPC = null;
        }
        
        // 대화 상태 초기화
        currentDialogueLines = null;
        currentSpeakerName = null;
        currentPortrait = null;
        currentShowPortrait = true;
        currentDialogueIndex = 0;
        currentPlayer = null;
    }
    
    public bool IsInDialogue()
    {
        return isInDialogue;
    }
    
    void Update()
    {
        // 대화 중이고 E 또는 Space 키를 누르면 대화 진행
        if (isInDialogue && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space)))
        {
            ContinueDialogueInternal();
        }
    }
}

