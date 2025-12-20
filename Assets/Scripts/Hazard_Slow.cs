using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hazard_Slow : MonoBehaviour
{

  
    public float multiple; //속도 감소 값 


    private void OnTriggerEnter2D(Collider2D other){
        if(!other.CompareTag("Player")) return ;
        
    }

}
