using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageExitTrigger : MonoBehaviour
{
    public int stageNumber;

    private void OnTriggerEnter(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ShowDynamicSelection();
        }
    }

    private void ShowDynamicSelection()
    {
        List<string> options = new List<string>();
        LossManager lm = LossManager.Instance;

        if (stageNumber >= 2) AddOptionIfAvailable(options, lm.isGuidanceLost, "Lose Guidance");
        if (stageNumber >= 3)
        {
            AddOptionIfAvailable(options, lm.isSoundLost, "Lose Sound");
            AddOptionIfAvailable(options, lm.isColorLost, "Lose Color");
        }
        if (stageNumber >= 4) AddOptionIfAvailable(options, lm.isDialogueLost, "Lose Dialogue");
        if (stageNumber >= 5) AddOptionIfAvailable(options, lm.isVisionLost, "Lose Vision");
        if (stageNumber >= 6) AddOptionIfAvailable(options, lm.isSpeedLost, "Reduce Speed");

        if (options.Count == 0 && stageNumber < 2) return;

        options.Add("Stay here");
        lm.ShowStageSelection(options.ToArray());
    }

    private void AddOptionIfAvailable(List<string> options, bool isLost, string optionName)
    {
        if (!isLost) options.Add(optionName);
    }
}
