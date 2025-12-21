using UnityEngine;
using TMPro;
using System.Collections;

public class EndingCredit : MonoBehaviour
{
    public TextMeshProUGUI endingText;
    public RectTransform textRectTransform;
    public float scrollSpeed = 60f;
    public float endYPosition = 500f; // [The End]가 중앙에 올 때 멈출 Y값

    void Start()
    {
        // 텍스트 내용 세팅
        string creditContent = 
            "7조: Left Behind\n\n\n" +
            "기획: 김강희\n\n" +
            "그래픽: 연정안\n\n" +
            "개발: 정윤아\n\n" +
            "개발: 황영서\n\n" +
            "개발: 조서연\n\n\n\n\n\n\n" +
            "[The End]";

        endingText.text = creditContent;
        endingText.alignment = TextAlignmentOptions.Center;

        StartCoroutine(ScrollTextRoutine());
    }

    IEnumerator ScrollTextRoutine()
    {
        // 아래에서 위로 스크롤 (시작 위치는 -값으로 적절히 조절)
        textRectTransform.anchoredPosition = new Vector2(0, -450f);

        // 정해진 위치(endYPosition)까지 올라감
        while (textRectTransform.anchoredPosition.y < endYPosition)
        {
            textRectTransform.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;
            yield return null;
        }

        // 정확히 목표 위치에 고정
        textRectTransform.anchoredPosition = new Vector2(textRectTransform.anchoredPosition.x, endYPosition);

        // 3초 대기 후 프로그램 종료
        yield return new WaitForSeconds(3f);

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}