using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ClimbingGame : MonoBehaviour
{
    [Header("설정 값")]
    public float slideSpeed = 1.0f;
    public float upwardForce = 1.5f;
    public float targetY = 10.0f;
    public float failY = -5.0f;
    public string nextSceneName = "PersistentScene";

    [Header("UI 연결")]
    public Slider progressSlider;
    public GameObject resultPanel;
    public TMPro.TextMeshProUGUI resultText;
    public TMPro.TextMeshProUGUI buttonText;

    private bool isGameOver = false;

    


    private void Start() {
        if(PlayerController.Instance != null){
           PlayerController.Instance.enabled = false; 
           if(PlayerController.Instance.TryGetComponent(out Rigidbody2D rb)){
            rb.simulated = false; 
           }
        }

        
    }
    // Update is called once per frame
    void Update()
    {
        if (isGameOver) return;

        transform.Translate(Vector3.down * slideSpeed * Time.deltaTime);

        

        if (Input.GetKeyDown(KeyCode.Space))
        {
            GoUp();
        }

        CheckStatus();

        UpdateUI();
    }

    void GoUp()
    {
        transform.Translate(Vector3.up * upwardForce);
        if (CameraShake.Instance != null) CameraShake.Instance.Shake(0.1f, 0.2f);
    }

    void CheckStatus()
    {
        if (transform.position.y >= targetY)
        {
            EndGame("축하합니다! 성공!", "다음 단계로");
            
        } else if (transform.position.y <= failY) 
        {
            EndGame("실패했습니다...", "다시 시도...");
        }
    }

    void EndGame(string message, string btnText)
    {
        isGameOver = true;
        resultPanel.SetActive(true);
        resultText.text = message;
        if (buttonText != null) buttonText.text = btnText;
        PlayerController.Instance.enabled = true; 
    }

    public void OnResultButtonClick()
    {
        Time.timeScale = 1f;

        if (!resultText.text.Contains("성공"))
        {
            Destroy(gameObject); 
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        } else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    void UpdateUI()
    {
        if (progressSlider != null)
        {
            float progress = Mathf.InverseLerp(failY, targetY, transform.position.y);
            progressSlider.value = progress;
        }
    }

    

}
