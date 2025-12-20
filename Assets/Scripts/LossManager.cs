using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_POST_PROCESSING_STACK_V2
using UnityEngine.Rendering.PostProcessing;
#endif

public class LossManager : MonoBehaviour
{
    public static LossManager Instance;

    [Header("Settings")]
#if UNITY_POST_PROCESSING_STACK_V2
    public PostProcessVolume globalVolume;
#else
    public GameObject globalVolume; // Post Processing Stack이 없을 경우 대비
#endif
    
    [Header("UI Settings")]
    public GameObject choicePanel;

    [Header("UI 가변 설정")]
public TMPro.TextMeshProUGUI titleText;
public GameObject[] selectionButtons;
public TMPro.TextMeshProUGUI[] buttonTexts;

    [Header("Loss States")]
    public bool isGuidanceLost = false;
    public bool isColorLost = false;
    public bool isSoundLost = false;
    public bool isDialogueLost = false;
    public bool isVisionLost = false;
    public bool isSpeedLost = false;

    private void Awake()
    {
        if (Instance==null) Instance = this;
        else Destroy(gameObject);
    }

    public void LoseGuidance() { isGuidanceLost = true; ApplyGuidanceLoss(); }
    public void LoseColor() { isColorLost = true; ApplyColorLoss(); }
    public void LoseSound() { isSoundLost = true; ApplySoundLoss(); }
    public void LoseVision() { isVisionLost = true; }
    public void LoseDialogue() { isDialogueLost = true; }

    private void ApplyGuidanceLoss()
    {
        // 미니맵 끄는 로직인데... 필요 없으면 지울게용
        GameObject miniMap = GameObject.Find("MiniMap");
        if (miniMap != null) miniMap.SetActive(false);

        // 상호작용 아이콘 끄기
        GameObject interactionUI = GameObject.Find("InteractionCanvas");
        if (interactionUI != null) interactionUI.SetActive(false);
    }

    private void ApplyColorLoss()
    {
#if UNITY_POST_PROCESSING_STACK_V2
        if (globalVolume != null && globalVolume.profile.TryGetSettings(out ColorGrading colorGrading))
        {
            colorGrading.saturation.value = -100f;
        }
#else
        Debug.LogWarning("[LossManager] Post Processing Stack v2가 설치되지 않아 색상 상실 효과를 적용할 수 없습니다.");
        // Post Processing이 없을 경우 대체 방법 구현 가능
        // 예: Camera의 색상 필터, Material의 색상 조정 등
#endif
    }

    private void ApplySoundLoss()
    {
        GameObject bgm = GameObject.Find("BGMPlayer");
        if (bgm != null && bgm.TryGetComponent<AudioSource>(out AudioSource source))
        {
            source.Stop();
            Debug.Log("소리 상실: 배경음악(BGM)이 정지되었습니다.");
        } else
        {
            Debug.LogWarning("BGMPlayer를 찾을 수 없거나 AudioSource가 없습니다.");
        }
    }

    public void ShowLossSelection()
    {
        if (choicePanel != null)
        {
        choicePanel.SetActive(true);

        GameObject dialogueUI = GameObject.Find("DialogueCanvas");
        if (dialogueUI != null) dialogueUI.SetActive(false);

        // 플레이어 멈추기 (이미 있다면 생략 가능)
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null) player.SetCanMove(false);
        }
    }

    public void ShowStageSelection(string[] options)
    {
        if (choicePanel != null)
        {
            choicePanel.SetActive(true);
        
            for (int i = 0; i < selectionButtons.Length; i++)
            {
                selectionButtons[i].SetActive(false);
            }

            for (int i = 0; i < options.Length; i++)
            {
                if (i < selectionButtons.Length)
                {
                    selectionButtons[i].SetActive(true);
                    buttonTexts[i].text = options[i];
                }
            }

            GameObject dialogueUI = GameObject.Find("DialogueCanvas");
            if (dialogueUI != null) dialogueUI.SetActive(false);
            if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(false);
        }
    }

    public void OnSelectionOption(int index)
    {
        string selectedOption = buttonTexts[index].text;

        if (selectedOption == "Lose Guidance") LoseGuidance();
        else if (selectedOption == "Lose Color") LoseColor();
        else if (selectedOption == "Lose Sound") LoseSound();
        else if (selectedOption == "Lose Dialogue") LoseDialogue();
        else if (selectedOption == "Lose Vision") LoseVision();
        else if (selectedOption == "Reduce Speed") LoseSpeed();
        else if (selectedOption == "Stay here") { /* 아무것도 안 함 */ }

        choicePanel.SetActive(false);
        if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
    }
    
    public void LoseSpeed()
    {
        isSpeedLost = true;
        Debug.Log("이동 능력 상실: 플레이어의 속도가 감소했습니다.");
    }
}
