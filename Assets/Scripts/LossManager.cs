using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class LossManager : MonoBehaviour
{
    public static LossManager Instance;

    [Header("Settings")]
    public PostProcessVolume globalVolume;
    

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
    
    private void ApplyGuidanceLoss()
    {
        GameObject miniMap = GameObject.Find("MiniMap");
        if (miniMap != null) miniMap.SetActive(false);
    }

    private void ApplyColorLoss()
    {
        if (globalVolume != null && globalVolume.profile.TryGetSettings(out ColorGrading colorGrading))
        {
            colorGrading.saturation.value = -100f;

        }
    }

    private void ApplySoundLoss()
    {
        GameObject bgm = GameObject.Find("BGMPlayer");
        if (bgm != null && bgm.TryGetComponent<AudioSource>(out AudioSource source))
        {
            source.Stop();
        }
    }
}
