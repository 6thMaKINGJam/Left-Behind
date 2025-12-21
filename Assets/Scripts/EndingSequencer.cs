using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class EndingSequencer : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject gameUI;
    public GameObject endingCanvas;
    public Button forwardButton;
    public TextMeshProUGUI endingText;
    public RectTransform textRectTransform;

    [Header("Background Settings")]
    public GameObject blackPanel; 
    public GameObject testMask;
    [Header("Player Settings")]
    public GameObject player;
    public float walkSpeed = 1.0f;
    public float shrinkSpeed = 0.08f; 

    [Header("Scroll Settings")]
    public float scrollSpeed = 40f;
    public float startYPosition = -1200f;
    public float endYPosition = 2000f;

    private bool isShrinkingAndMoving = false; 

    void Start()
    {
        gameUI.SetActive(false);
        endingCanvas.SetActive(true);
        forwardButton.gameObject.SetActive(false); 
        
        if(blackPanel != null) blackPanel.SetActive(true);
        if(testMask != null) testMask.SetActive(false);
        
        textRectTransform.anchoredPosition = new Vector2(0, startYPosition);

        StartCoroutine(OpeningSequence());
    }

    IEnumerator OpeningSequence()
    {
        isShrinkingAndMoving = true;
        yield return new WaitForSeconds(3f);
        
        isShrinkingAndMoving = false;
        forwardButton.gameObject.SetActive(true);
    }

    public void OnForwardButtonClick()
    {
        forwardButton.gameObject.SetActive(false); 
        
        if(blackPanel != null) blackPanel.SetActive(false);
        if(testMask != null) testMask.SetActive(true);

        StartCoroutine(FinalEndingRoutine());
    }

    IEnumerator FinalEndingRoutine()
    {
        yield return StartCoroutine(ScrollTextRoutine());

        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("EndingScene");
    }

    IEnumerator ScrollTextRoutine()
    {
        string[] lines = {
            "한때 이곳은 안전했고,", "아무것도 변하지 않아도 괜찮은 장소였다.",
            "너는 그 안정을 떠나기 위해", "스스로를 조금씩 깎아냈다.",
            "편리함과 익숙함,", "그리고 안전하다고 믿었던 것들까지.",
            "그 선택들은 너를 불완전하게 만들었지만,", "멈춰 있던 이 길에", "처음으로 균열을 냈다.",
            "사람들은 보물을 얻기 위해", "더 많은 것을 가지려 한다.",
            "그러나 너는 반대로,", "하나씩 잃어가며 여기까지 왔다.",
            "보물은 이곳에 남아 있지 않다.", "이미 네가 지나온 선택 속에 있었다.",
            "그렇다면 묻고 싶다.", "불편함을 감수하고,", "불완전해진 채로도", "멈추지 않기로 한 그 선택은",
            "정말로 가치 없는 것이었을까?", "이 끝은 정지점이 아니다.", "이제,", "다시 한 번", "선택할 차례다."
        };
        endingText.text = string.Join("\n\n", lines);

        while (textRectTransform.anchoredPosition.y < endYPosition)
        {
            textRectTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
            yield return null;
        }
    }

    void Update()
    {
        if (isShrinkingAndMoving)
        {
            player.transform.position += player.transform.forward * walkSpeed * Time.deltaTime;
            
            player.transform.localScale -= Vector3.one * shrinkSpeed * Time.deltaTime;
            
            if (player.transform.localScale.x < 0) 
                player.transform.localScale = Vector3.zero;
        }
    }
}