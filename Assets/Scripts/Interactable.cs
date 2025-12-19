using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [Header("상호작용 설정")]
    [SerializeField] protected bool canInteract = true;
    [SerializeField] protected string interactionPrompt = "상호작용 (E 또는 Space)";
    
    public virtual bool CanInteract()
    {
        return canInteract;
    }
    
    public abstract void Interact(PlayerController player);
}

