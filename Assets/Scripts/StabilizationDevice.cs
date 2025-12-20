using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class StabilizationDevice : Interactable
{
    [Header("연타 미니게임 설정")]
    [SerializeField] private float timeLimit = 10f; // 제한 시간 (초)
    [SerializeField] private int requiredHits = 20; // 필요한 연타 횟수
    
    [Header("카메라 쉐이크 설정")]
    [SerializeField] private float shakeIntensity = 0.1f; // 쉐이크 강도
    [SerializeField] private float shakeDuration = 0.2f; // 각 연타마다 쉐이크 지속 시간
    
    [Header("UI 설정")]
    [SerializeField] private GameObject miniGameUIPanel; // 미니게임 UI 패널
    [SerializeField] private TextMeshProUGUI hitCountText; // 연타 횟수 텍스트
    [SerializeField] private TextMeshProUGUI timeRemainingText; // 남은 시간 텍스트
    
    [Header("상태 표시 (디버그용)")]
    [SerializeField] private bool showDebugInfo = true;
    
    private bool isActive = false; // 미니게임이 활성화되어 있는지
    private bool isBroken = false; // 장치가 부서졌는지
    private float timeRemaining = 0f; // 남은 시간
    private int hitCount = 0; // 현재 연타 횟수
    private PlayerController currentPlayer;
    
    void Start()
    {
        // 초기 상태 설정
        isActive = false;
        isBroken = false;
        
        // UI 초기화
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
    }
    
    void Update()
    {
        // 미니게임이 활성화되어 있으면
        if (isActive && !isBroken)
        {
            // 시간 감소
            timeRemaining -= Time.deltaTime;
            
            // UI 업데이트
            UpdateUI();
            
            // 시간 초과 시 실패
            if (timeRemaining <= 0f)
            {
                OnGameFailed();
            }
            
            // E키 또는 Space키 입력 감지 (연타)
            if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
            {
                OnHit();
            }
        }
    }
    
    private void UpdateUI()
    {
        if (hitCountText != null)
        {
            hitCountText.text = $"연타: {hitCount}/{requiredHits}";
        }
        
        if (timeRemainingText != null)
        {
            timeRemainingText.text = $"남은 시간: {timeRemaining:F1}초";
        }
    }
    
    public override void Interact(PlayerController player)
    {
        if (!CanInteract()) return;
        
        // 이미 부서진 장치는 상호작용 불가
        if (isBroken)
        {
            Debug.Log("[StabilizationDevice] 장치가 이미 부서졌습니다.");
            return;
        }
        
        // 이미 활성화되어 있으면 무시
        if (isActive)
        {
            return;
        }
        
        // 미니게임 시작
        StartMiniGame(player);
    }
    
    private void StartMiniGame(PlayerController player)
    {
        currentPlayer = player;
        isActive = true;
        timeRemaining = timeLimit;
        hitCount = 0;
        
        // 플레이어 이동 비활성화
        if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(false);
        }
        
        // UI 표시
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(true);
        }
        
        UpdateUI();
        
        Debug.Log($"[StabilizationDevice] 연타 미니게임 시작! {timeLimit}초 안에 {requiredHits}번 연타하세요!");
        
        if (showDebugInfo)
        {
            Debug.Log($"[StabilizationDevice] E 또는 Space 키를 빠르게 연타하세요!");
        }
    }
    
    private void OnHit()
    {
        if (!isActive || isBroken) return;
        
        hitCount++;
        
        // 카메라 쉐이크 효과
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.Shake(shakeDuration, shakeIntensity);
        }
        
        if (showDebugInfo)
        {
            Debug.Log($"[StabilizationDevice] 연타: {hitCount}/{requiredHits} | 남은 시간: {timeRemaining:F2}초");
        }
        
        // 목표 달성 시
        if (hitCount >= requiredHits)
        {
            OnGameSuccess();
        }
    }
    
    private void OnGameSuccess()
    {
        isActive = false;
        isBroken = true;
        
        // UI 숨김
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
        
        Debug.Log("[StabilizationDevice] 성공! 장치가 부서졌습니다.");
        
        // 플레이어 이동 재개
        if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(true);
        }
        
        // 카메라 쉐이크 중지
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.StopShake();
        }
        
        // 상실 선택창 표시
        if (LossManager.Instance != null)
        {
           // LossManager.Instance.ShowLossSelection();
        }
        else
        {
            Debug.LogWarning("[StabilizationDevice] LossManager를 찾을 수 없습니다!");
        }
        
        // 장치 비활성화 또는 파괴 효과
        OnDeviceBroken();
    }
    
    private void OnGameFailed()
    {
        isActive = false;
        
        // UI 숨김
        if (miniGameUIPanel != null)
        {
            miniGameUIPanel.SetActive(false);
        }
        
        Debug.Log("[StabilizationDevice] 실패! 시간이 초과되었습니다.");
        
        // 플레이어 이동 재개
        if (currentPlayer != null)
        {
            currentPlayer.SetCanMove(true);
        }
        
        // 카메라 쉐이크 중지
        if (CameraShake.Instance != null)
        {
            CameraShake.Instance.StopShake();
        }
        
        // 실패 시 재시도 가능하도록 상태 초기화
        canInteract = true;
    }
    
    private void OnDeviceBroken()
    {
        // 장치가 부서진 효과
        // 예: 스프라이트 변경, 파티클 효과, 사운드 등
        
        // 더 이상 상호작용 불가능하도록 설정
        canInteract = false;
        
        // 오브젝트 비활성화 (선택사항)
        // gameObject.SetActive(false);
    }
    
    public override bool CanInteract()
    {
        return base.CanInteract() && !isBroken && !isActive;
    }
}

