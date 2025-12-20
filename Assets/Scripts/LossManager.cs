using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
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
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬 전환 시 필요한 UI 요소들 재찾기
        RefreshUIReferences();
        
        // 씬 전환 시 Post Processing Volume 재찾기 (매 씬마다 재찾기)
#if UNITY_POST_PROCESSING_STACK_V2
        globalVolume = FindObjectOfType<PostProcessVolume>();
        if (globalVolume == null)
        {
            Debug.LogWarning("[LossManager] Post Processing Volume을 찾을 수 없습니다. 씬에 Post Process Volume이 있는지 확인하세요.");
        }
#else
        // Post Processing Stack이 없을 경우 대비
        // globalVolume은 GameObject 타입이므로 필요시 여기서 처리
#endif

        // 씬 전환 시 이미 적용된 상실 효과들 재적용
        ReapplyLossEffects();
    }

    private void ReapplyLossEffects()
    {
        // 이미 상실된 효과들을 새 씬에서도 재적용
        if (isGuidanceLost)
        {
            ApplyGuidanceLoss();
        }
        
        if (isColorLost)
        {
            ApplyColorLoss();
        }
        
        if (isSoundLost)
        {
            ApplySoundLoss();
        }
        
        // 시야 상실과 이동 속도 상실은 다른 매니저들이 처리하므로 여기서는 재적용할 필요 없음
    }

    private void RefreshUIReferences()
    {
        // ChoicePanel 재찾기 (필요한 경우)
        if (choicePanel == null)
        {
            GameObject canvas = GameObject.Find("ChoiceCanvas");
            if (canvas != null)
            {
                choicePanel = canvas;
                // ChoiceCanvas의 자식으로 ChoicePanel 찾기 시도
                Transform panel = canvas.transform.Find("ChoicePanel");
                if (panel != null)
                {
                    choicePanel = panel.gameObject;
                }
            }
        }

        // SelectionButtons와 ButtonTexts는 Inspector에서 설정된 것을 사용하므로
        // 씬마다 재찾을 필요는 없지만, 만약 필요하다면 여기에 추가할 수 있습니다.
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
        List<string> options = new List<string>();

        int stageNumber = StageManager.Instance.GetCurrentStageNumber();

        if (stageNumber >= 2) AddOptionIfAvailable(options, isGuidanceLost, "Lose Guidance");
        if (stageNumber >= 3)
        {
            AddOptionIfAvailable(options, isSoundLost, "Lose Sound");
            AddOptionIfAvailable(options, isColorLost, "Lose Color");
        }
        if (stageNumber >= 4) AddOptionIfAvailable(options, isDialogueLost, "Lose Dialogue");
        if (stageNumber >= 5) AddOptionIfAvailable(options, isVisionLost, "Lose Vision");
        if (stageNumber >= 6) AddOptionIfAvailable(options, isSpeedLost, "Reduce Speed");

        if (options.Count == 0 && stageNumber < 2) {
            StageManager.Instance.LoadNextStage();
            return;
        }

        options.Add("Stay here");
        ShowStageSelection(options.ToArray());
    }

    private void AddOptionIfAvailable(List<string> options, bool isLost, string optionName)
    {
        if (!isLost) options.Add(optionName);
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

            // DialogueCanvas 찾기 (PersistentScene에 있으면 항상 찾을 수 있음)
            GameObject dialogueCanvas = GameObject.Find("DialogueCanvas");
            if (dialogueCanvas != null) dialogueCanvas.SetActive(false);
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

        StageManager.Instance.LoadNextStage();
        
        if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
    }
    
    public void LoseSpeed()
    {
        isSpeedLost = true;
        Debug.Log("이동 능력 상실: 플레이어의 속도가 감소했습니다.");
    }
}
