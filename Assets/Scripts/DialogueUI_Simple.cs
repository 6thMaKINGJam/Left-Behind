using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// TextMeshPro 없이 기본 Text 컴포넌트를 사용하는 간단한 대화 UI
/// TextMeshPro를 사용하려면 DialogueUI.cs를 사용하세요.
/// </summary>
public class DialogueUI_Simple : MonoBehaviour
{
    [Header("UI 요소")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Text nameText;
    [SerializeField] private Text dialogueText;
    [SerializeField] private Image portraitImage; // NPC 초상화 (선택사항)
    
    [Header("애니메이션 설정")]
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private bool useTypingEffect = true;
    
    [Header("다음 대화 표시")]
    [SerializeField] private GameObject continueIndicator;
    
    private bool isTyping = false;
    private string currentDialogue;
    
    void Start()
    {
        // 초기에는 대화 UI 숨김
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
        
        if (continueIndicator != null)
        {
            continueIndicator.SetActive(false);
        }
    }
    
    public void ShowDialogue(string speakerName, string dialogue, Sprite portrait = null)
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }
        
        // 이름 설정
        if (nameText != null)
        {
            nameText.text = speakerName;
        }
        
        // 초상화 설정
        if (portraitImage != null && portrait != null)
        {
            portraitImage.sprite = portrait;
            portraitImage.enabled = true;
        }
        else if (portraitImage != null)
        {
            portraitImage.enabled = false;
        }
        
        // 대화 텍스트 표시
        currentDialogue = dialogue;
        if (useTypingEffect)
        {
            StartCoroutine(TypeDialogue(dialogue));
        }
        else
        {
            if (dialogueText != null)
            {
                dialogueText.text = dialogue;
            }
            ShowContinueIndicator();
        }
    }
    
    private System.Collections.IEnumerator TypeDialogue(string dialogue)
    {
        isTyping = true;
        
        if (continueIndicator != null)
        {
            continueIndicator.SetActive(false);
        }
        
        if (dialogueText != null)
        {
            dialogueText.text = "";
            
            foreach (char letter in dialogue.ToCharArray())
            {
                dialogueText.text += letter;
                yield return new WaitForSeconds(typingSpeed);
            }
        }
        
        isTyping = false;
        ShowContinueIndicator();
    }
    
    private void ShowContinueIndicator()
    {
        if (continueIndicator != null)
        {
            continueIndicator.SetActive(true);
        }
    }
    
    public void HideDialogue()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
        
        if (continueIndicator != null)
        {
            continueIndicator.SetActive(false);
        }
        
        StopAllCoroutines();
        isTyping = false;
    }
    
    public bool IsTyping()
    {
        return isTyping;
    }
    
    public void SkipTyping()
    {
        if (isTyping && dialogueText != null)
        {
            StopAllCoroutines();
            dialogueText.text = currentDialogue;
            isTyping = false;
            ShowContinueIndicator();
        }
    }
}

