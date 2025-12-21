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
            
            // 즉시 ChoiceCanvas 찾고 비활성화
            RefreshUIReferences();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // 초기 상태: ChoiceCanvas 비활성화 (확실하게)
        EnsureChoiceCanvasIsInactive();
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
        
        // 씬 전환 시 ChoiceCanvas 비활성화 (선택 화면이 아닐 때)
        EnsureChoiceCanvasIsInactive();
        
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

    /// <summary>
    /// ChoiceCanvas가 비활성화 상태인지 확인하고 필요시 비활성화
    /// </summary>
    private void EnsureChoiceCanvasIsInactive()
    {
        // ChoicePanel이 없으면 찾기
        if (choicePanel == null)
        {
            RefreshUIReferences();
        }

        if (choicePanel != null)
        {
            if (choicePanel.activeSelf)
            {
                Debug.Log($"[LossManager] ChoiceCanvas를 비활성화합니다: {choicePanel.name}");
                choicePanel.SetActive(false);
            }
        }
        else
        {
            // ChoiceCanvas 자체를 찾아서 비활성화 시도
            GameObject choiceCanvas = GameObject.Find("ChoiceCanvas");
            if (choiceCanvas != null && choiceCanvas.activeSelf)
            {
                Debug.Log("[LossManager] ChoiceCanvas를 직접 찾아 비활성화합니다.");
                choiceCanvas.SetActive(false);
            }
        }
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
            // ChoiceCanvas 찾기
            GameObject canvas = GameObject.Find("ChoiceCanvas");
            if (canvas != null)
            {
                Debug.Log("[LossManager] ChoiceCanvas 찾음");
                
                // ChoiceCanvas 자체가 패널일 수도 있고, 자식으로 ChoicePanel이 있을 수도 있음
                // 먼저 자식으로 ChoicePanel 찾기 시도
                Transform panel = canvas.transform.Find("ChoicePanel");
                if (panel != null)
                {
                    choicePanel = panel.gameObject;
                    Debug.Log($"[LossManager] ChoicePanel 찾음 (자식): {choicePanel.name}");
                }
                else
                {
                    // 자식이 없으면 ChoiceCanvas 자체를 사용
                    choicePanel = canvas;
                    Debug.Log($"[LossManager] ChoiceCanvas를 패널로 사용: {choicePanel.name}");
                }
            }
            else
            {
                Debug.LogWarning("[LossManager] ChoiceCanvas를 찾을 수 없습니다. PersistentScene에 ChoiceCanvas가 있는지 확인하세요.");
            }
        }
        else
        {
            Debug.Log($"[LossManager] ChoicePanel 이미 할당됨: {choicePanel.name}");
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
        if (AudioManager.instance != null)
        {
            AudioManager.instance.StopAll();
            Debug.Log("소리 상실: AudioManager를 통해 모든 사운드를 정지했습니다.");
        }
        else
        {
            // 혹시 모르니 기존 방식도 남겨둠
            GameObject bgm = GameObject.Find("BGMPlayer");
            if (bgm != null && bgm.TryGetComponent<AudioSource>(out AudioSource source))
            {
                source.Stop();
            }
        }
    }

    public void ShowLossSelection()
    {
        Debug.Log("[LossManager] ShowLossSelection() 호출됨");
        
        // ChoicePanel이 없으면 다시 찾기
        if (choicePanel == null)
        {
            Debug.Log("[LossManager] ChoicePanel을 찾는 중...");
            RefreshUIReferences();
        }

        // ChoicePanel을 찾지 못했으면 경고
        if (choicePanel == null)
        {
            Debug.LogError("[LossManager] ChoicePanel을 찾을 수 없습니다. PersistentScene에 ChoiceCanvas가 있는지 확인하세요.");
            // ChoicePanel이 없어도 다음 스테이지로 진행
            if (StageManager.Instance != null)
            {
                StageManager.Instance.LoadNextStage();
            }
            return;
        }

        List<string> options = new List<string>();

        int stageNumber = StageManager.Instance.GetCurrentStageNumber();
        Debug.Log($"[LossManager] 현재 스테이지 번호: {stageNumber}");

        if (stageNumber >= 2) AddOptionIfAvailable(options, isGuidanceLost, "안내 상실");
        if (stageNumber >= 3)
        {
            AddOptionIfAvailable(options, isSoundLost, "소리 상실");
            AddOptionIfAvailable(options, isColorLost, "색감 상실");
        }
        if (stageNumber >= 4) AddOptionIfAvailable(options, isDialogueLost, "대화 상실");
        if (stageNumber >= 5) AddOptionIfAvailable(options, isVisionLost, "시야 상실");
        if (stageNumber >= 6) AddOptionIfAvailable(options, isSpeedLost, "이동능력 감소");

        if (options.Count == 0 && stageNumber < 2) {
            Debug.Log("[LossManager] 선택할 옵션이 없어 바로 다음 스테이지로 이동합니다.");
            StageManager.Instance.LoadNextStage();
            return;
        }

        options.Add("아무것도 잃지 않고 머무르기");
        ShowStageSelection(options.ToArray());
    }

    private void AddOptionIfAvailable(List<string> options, bool isLost, string optionName)
    {
        if (!isLost) options.Add(optionName);
    }

    public void ShowStageSelection(string[] options)
    {
        Debug.Log($"[LossManager] ShowStageSelection() 호출됨. 옵션 수: {options.Length}");
        
        // ChoicePanel이 없으면 다시 찾기 시도
        if (choicePanel == null)
        {
            Debug.LogWarning("[LossManager] ChoicePanel이 null입니다. 다시 찾는 중...");
            RefreshUIReferences();
        }

        if (choicePanel != null)
        {
            Debug.Log($"[LossManager] ChoicePanel 활성화: {choicePanel.name}");
            choicePanel.SetActive(true);
        
            // 선택 버튼 초기화
            if (selectionButtons != null && buttonTexts != null)
            {
                for (int i = 0; i < selectionButtons.Length; i++)
                {
                    selectionButtons[i].SetActive(false);
                }

                for (int i = 0; i < options.Length; i++)
                {
                    if (i < selectionButtons.Length && i < buttonTexts.Length)
                    {
                        selectionButtons[i].SetActive(true);
                        buttonTexts[i].text = options[i];
                        Debug.Log($"[LossManager] 버튼 {i} 설정: {options[i]}");

                        int index = i; // 클로저 이슈 방지를 위한 로컬 변수 복사
                        UnityEngine.UI.Button btn = selectionButtons[index].GetComponent<UnityEngine.UI.Button>();
                        btn.onClick.RemoveAllListeners(); // 기존 리스너 제거 (중복 방지)
                        btn.onClick.AddListener(() => OnSelectionOption(index));
                    }
                }
            }
            /*else
            {
                Debug.LogError("[LossManager] selectionButtons 또는 buttonTexts가 할당되지 않았습니다. Inspector에서 확인하세요.");
            }

            // DialogueCanvas 숨기기 (PersistentScene에 있으면 항상 찾을 수 있음)
            GameObject dialogueCanvas = GameObject.Find("DialogueCanvas");
            if (dialogueCanvas != null)
            {
                dialogueCanvas.SetActive(false);
                Debug.Log("[LossManager] DialogueCanvas 숨김");
            }*/
            
            // 플레이어 이동 비활성화
            if (PlayerController.Instance != null)
            {
                PlayerController.Instance.SetCanMove(false);
            }
        }
    }

    public void OnSelectionOption(int index)
    {
        string selectedOption = buttonTexts[index].text;

        if (selectedOption.Contains("안내")) LoseGuidance();
        else if (selectedOption.Contains("색")) LoseColor();
        else if (selectedOption.Contains("소리")) LoseSound();
        else if (selectedOption.Contains("대화")) LoseDialogue();
        else if (selectedOption.Contains("시야")) LoseVision();
        else if (selectedOption.Contains("이동")) LoseSpeed();
        else if (selectedOption.Contains("아무")) { /* 아무것도 안 함 */ }

        choicePanel.SetActive(false);

        if (!selectedOption.Contains("머무르기"))
        {
            if (StageManager.Instance != null)
            {
                Debug.Log("[LossManager] StageManager.LoadNextStage() 실행!");
                StageManager.Instance.LoadNextStage();
            }
        }
        else
        {
            // 머무르기를 선택한 경우에만 이동 제한을 풀어줌
            if (PlayerController.Instance != null) 
                PlayerController.Instance.SetCanMove(true);
        }

        /*if (StageManager.Instance != null)
        {
            StageManager.Instance.LoadNextStage();
        }

    // 플레이어 이동 제한 해제
    if (PlayerController.Instance != null)
    {
        PlayerController.Instance.SetCanMove(true);
    }
        //StageManager.Instance.LoadNextStage();
        
        //if (PlayerController.Instance != null) PlayerController.Instance.SetCanMove(true);
    */}
    
    public void LoseSpeed()
    {
        isSpeedLost = true;
        Debug.Log("이동 능력 상실: 플레이어의 속도가 감소했습니다.");
    }
}
