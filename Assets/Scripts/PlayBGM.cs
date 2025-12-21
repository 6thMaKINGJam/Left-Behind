using UnityEngine;

public class PlayBGM : MonoBehaviour
{
    public string bgmName; 

    void Start()
    {
        if (AudioManager.instance != null)
        {
            // 1. 일단 모든 소리를 정지시킨다 (Stage1 브금 포함)
            AudioManager.instance.StopAll();

            // 2. 그 다음 현재 씬의 브금을 재생한다
            AudioManager.instance.Play(bgmName);
            
            Debug.Log($"[BGM] 기존 사운드 중지 후 '{bgmName}' 재생 시작");
        }
    }
}