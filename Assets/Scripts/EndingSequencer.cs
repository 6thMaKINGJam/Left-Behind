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

    [Header("Player Settings")]
    public GameObject player;
    public float walkSpeed = 1.0f;

    [Header("Scroll Settings")]
    public float scrollSpeed = 40f;
    public float startYPosition = -1200f; // 화면 아래 안보이는 곳
    public float endYPosition = 2000f;    // 화면 위로 완전히 사라지는 곳

    private bool isAutoWalking = true;    // 처음 자동 걷기
    private bool isFinalMoving = false;   // 마지막에 멀어지기
    private bool isScrolling = false;     // 텍스트 스크롤 중

    void Start()
    {
        // 1. 초기화
        gameUI.SetActive(false);
        endingCanvas.SetActive(true);
        forwardButton.gameObject.SetActive(false); // 처음엔 버튼 숨김
        
        // 텍스트 위치 초기화
        textRectTransform.anchoredPosition = new Vector2(0, startYPosition);

        StartCoroutine(OpeningSequence());
    }

    IEnumerator OpeningSequence()
    {
        // 2. 캐릭터가 저 멀리 앞으로 3초간 걸어감
        isAutoWalking = true;
        yield return new WaitForSeconds(3f);
        
        // 3. 캐릭터 정지 후 [앞으로] 버튼 등장
        isAutoWalking = false;
        forwardButton.gameObject.SetActive(true);
    }

    // [앞으로] 버튼 클릭 시 실행
    public void OnForwardButtonClick()
    {
        forwardButton.gameObject.SetActive(false); // 버튼 삭제
        StartCoroutine(FinalEndingRoutine());
    }

    IEnumerator FinalEndingRoutine()
    {
        // 4. 텍스트 스크롤 시작
        yield return StartCoroutine(ScrollTextRoutine());

        // 5. 텍스트 다 올라가면 캐릭터가 아주 멀리 사라짐
        isFinalMoving = true;

        // 6. 7초 뒤 엔딩 씬으로 전환
        yield return new WaitForSeconds(7f);
        SceneManager.LoadScene("EndingScene");
    }

    IEnumerator ScrollTextRoutine()
    {
        // 텍스트 내용 합치기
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

        // 스크롤 루프
        while (textRectTransform.anchoredPosition.y < endYPosition)
        {
            textRectTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
            yield return null;
        }
    }

    void Update()
    {
        // 캐릭터 이동 로직 (무조건 '월드' 좌표의 앞방향으로 이동시켜 뒤돌아오지 않게 함)
        if (isAutoWalking)
        {
            // Vector3.forward 대신 캐릭터의 앞방향(transform.forward) 사용
            player.transform.position += player.transform.forward * walkSpeed * Time.deltaTime;
        }

        if (isFinalMoving)
        {
            // 점점 더 느려지며 작아지면서 지평선으로 사라짐
            player.transform.position += player.transform.forward * (walkSpeed * 0.5f) * Time.deltaTime;
            player.transform.localScale -= Vector3.one * 0.08f * Time.deltaTime;
            
            // 크기가 0 이하로 내려가지 않게 방지
            if (player.transform.localScale.x < 0) player.transform.localScale = Vector3.zero;
        }
    }
}