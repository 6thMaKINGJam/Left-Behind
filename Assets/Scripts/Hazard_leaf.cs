using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Hazard_leaf : MonoBehaviour
{

    private bool isSoundZone; 
    public string Sound;  //Sound zone 소리 

    //소리 나면 돼지 부를거긔 
    public void PigAlarm(){
        PigController.OnGlobalAlarm?.Invoke(); 
    }

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[SoundZone] Enter: {other.name}, tag={other.tag}");
        if (!other.CompareTag("Player")) return;

        isSoundZone= true; 

        //소리 내기 
        AudioManager.instance.Play(Sound); //진입 시 한번만 나면 됨 
        PigAlarm(); 

    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log($"[SlowZone] Enter: {other.name}, tag={other.tag}");
        if (!other.CompareTag("Player")) return;
        isSoundZone=false; 

        //소리 멈춤 
    }

    
}
