using System.Collections;
using UnityEngine;

/// <summary>
/// Scene2 시작 시 독백을 표시하는 인트로 시퀀스
/// </summary>
public class Scene2IntroSequence : MonoBehaviour
{
    [Header("시퀀스 설정")]
    [SerializeField] private float dialogueShowDelay = 0.5f; // 씬 로드 후 대화 표시까지의 지연 시간
    [SerializeField] private float dialogueDuration = 5f; // 대화가 표시되는 시간
    
    [Header("독백 UI")]
    [SerializeField] private MonologueUI monologueUI; // Inspector에서 할당
    
    private bool isSequenceActive = false;
    
    private void Start()
    {
        // Scene2에서만 실행
        if (StageManager.Instance != null && StageManager.Instance.GetCurrentStageNumber() == 2)
        {
            StartCoroutine(StartSequenceAfterDelay());
        }
    }
    
    private IEnumerator StartSequenceAfterDelay()
    {
        // 씬이 완전히 로드될 때까지 대기
        yield return new WaitForSeconds(dialogueShowDelay);
        
        // 필요한 컴포넌트 찾기
        if (!FindComponents())
        {
            Debug.LogWarning("[Scene2IntroSequence] 필요한 컴포넌트를 찾을 수 없습니다. 시퀀스를 건너뜁니다.");
            yield break;
        }
        
        // 시퀀스 시작
        StartCoroutine(IntroSequence());
    }
    
    private bool FindComponents()
    {
        // MonologueUI 찾기 (Inspector에서 할당되지 않았으면 자동으로 찾기)
        if (monologueUI == null)
        {
            monologueUI = FindObjectOfType<MonologueUI>();
            if (monologueUI == null)
            {
                Debug.LogWarning("[Scene2IntroSequence] MonologueUI를 찾을 수 없습니다. Inspector에서 할당하거나 씬에 MonologueUI가 있는지 확인하세요.");
                return false;
            }
        }
        
        return true;
    }
    
    private IEnumerator IntroSequence()
    {
        isSequenceActive = true;
        
        // 플레이어 이동 및 상호작용 비활성화
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(false);
            PlayerController.Instance.SetCanInteract(false);
            Debug.Log("[Scene2IntroSequence] 플레이어 이동 및 상호작용 비활성화");
        }
        
        // 독백 표시
        if (monologueUI != null)
        {
            string monologue = "길을 잃어 한참을 헤맸다… 수상한 빛무리를 따라 이동해보자";
            monologueUI.ShowMonologue(monologue);
            
            // 독백이 끝날 때까지 대기
            while (monologueUI.IsTyping())
            {
                yield return null;
            }
            yield return new WaitForSeconds(dialogueDuration);
            
            // 페이드 아웃 시작
            monologueUI.HideMonologue();
            
            // 페이드 아웃이 완료될 때까지 대기
            while (monologueUI.IsFadingOut())
            {
                yield return null;
            }
        }
        
        // 시퀀스 종료
        EndSequence();
    }
    
    private void EndSequence()
    {
        isSequenceActive = false;
        
        // 플레이어 이동 및 상호작용 활성화
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetCanMove(true);
            PlayerController.Instance.SetCanInteract(true);
            Debug.Log("[Scene2IntroSequence] 플레이어 이동 및 상호작용 활성화");
        }
    }
    
    public bool IsSequenceActive()
    {
        return isSequenceActive;
    }
}

