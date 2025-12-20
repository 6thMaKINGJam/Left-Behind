using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }
    
    private Vector3 originalPosition;
    private float shakeDuration = 0f;
    private float shakeIntensity = 0f;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        originalPosition = transform.localPosition;
    }
    
    void Update()
    {
        if (shakeDuration > 0)
        {
            // 랜덤한 오프셋 생성
            Vector3 randomOffset = Random.insideUnitCircle * shakeIntensity;
            transform.localPosition = originalPosition + new Vector3(randomOffset.x, randomOffset.y, 0);
            
            shakeDuration -= Time.deltaTime;
        }
        else
        {
            // 쉐이크 종료 시 원래 위치로 복귀
            transform.localPosition = originalPosition;
            shakeDuration = 0f;
        }
    }
    
    public void Shake(float duration, float intensity)
    {
        shakeDuration = duration;
        shakeIntensity = intensity;
    }
    
    public void StopShake()
    {
        shakeDuration = 0f;
        transform.localPosition = originalPosition;
    }
}

