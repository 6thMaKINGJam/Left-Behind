using UnityEngine;

public class Chest : InteractableObject
{
    [Header("상자 설정")]
    [SerializeField] private bool isOpen = false;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private Sprite closedSprite;
    
    [Header("아이템 설정")]
    [SerializeField] private string[] items = { "골드 100", "포션 1개" };
    
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
    }
    
    protected override void OnInteract()
    {
        if (!isOpen)
        {
            OpenChest();
        }
        else
        {
            Debug.Log("상자는 이미 열려있습니다.");
        }
    }
    
    private void OpenChest()
    {
        isOpen = true;
        UpdateSprite();
        
        Debug.Log("상자를 열었습니다!");
        foreach (string item in items)
        {
            Debug.Log($"획득: {item}");
        }
        
        // 더 이상 상호작용 불가능하도록 설정
        canInteract = false;
    }
    
    private void UpdateSprite()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = isOpen ? openSprite : closedSprite;
        }
    }
    
    public override bool CanInteract()
    {
        return base.CanInteract() && !isOpen;
    }
}

