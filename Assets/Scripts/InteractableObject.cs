using UnityEngine;

public class InteractableObject : Interactable
{
    [Header("오브젝트 설정")]
    [SerializeField] private string objectName = "상호작용 가능한 오브젝트";
    [SerializeField] private string interactionMessage = "이 오브젝트와 상호작용했습니다!";
    
    [Header("이벤트 설정")]
    [SerializeField] private bool destroyOnInteract = false;
    [SerializeField] private bool canInteractMultipleTimes = true;
    
    private bool hasInteracted = false;
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        Debug.Log($"[{objectName}]: {interactionMessage}");
        
        // 커스텀 이벤트 실행
        OnInteract();
        
        if (!canInteractMultipleTimes)
        {
            hasInteracted = true;
        }
        
        if (destroyOnInteract)
        {
            Destroy(gameObject);
        }
    }
    
    protected virtual void OnInteract()
    {
        // 상속받은 클래스에서 오버라이드하여 커스텀 동작 구현
    }
    
    public override bool CanInteract()
    {
        return base.CanInteract() && (canInteractMultipleTimes || !hasInteracted);
    }
}

