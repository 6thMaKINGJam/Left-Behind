using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hazard_Slow : MonoBehaviour
{

    [Range(0.05f, 1f)]
    public float slowMultiplier = 0.3f; // 30% 속도

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[SlowZone] Enter: {other.name}, tag={other.tag}");
        if (!other.CompareTag("Player")) return;

        if (PlayerController.Instance != null)
            PlayerController.Instance.SetSpeedMultiplier(slowMultiplier);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"[SlowZone] Enter: {other.name}, tag={other.tag}");
        if (!other.CompareTag("Player")) return;

        if (PlayerController.Instance != null)
            PlayerController.Instance.ResetSpeedMultiplier();
    }
    

}
