using UnityEngine;

public class PlayBGM : MonoBehaviour
{
    public string bgmName; 

    void Start()
    {
        if (AudioManager.instance != null)
        {
            // [중요] LossManager를 확인해서 이미 소리를 잃었다면 재생하지 않고 리턴!
            if (LossManager.Instance != null && LossManager.Instance.isSoundLost)
            {
                AudioManager.instance.StopAll();
                Debug.Log("소리 상실 상태이므로 BGM을 재생하지 않습니다.");
                return;
            }

            AudioManager.instance.StopAll();
            AudioManager.instance.Play(bgmName);
        }
    }
}