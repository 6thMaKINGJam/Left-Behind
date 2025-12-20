using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PigZoneType { Sound, Attack}

public class PigZone : MonoBehaviour
{

    [SerializeField] private PigZoneType zoneType; 
    private PigController pig; 

    // Start is called before the first frame update
    private void Awake() {
        pig = GetComponentInParent<PigController>(); //pig 
    }

    private void OnTriggerEnter2D(Collider2D other){
        if(!other.CompareTag("Player")) return ;
        pig.OnPlayerEnterZone(zoneType, other.transform); 
    }
    
    private void OnTriggerExit2D(Collider2D other){
        if(!other.CompareTag("Player")) return ;
        pig.OnPlayerExitZone(zoneType, other.transform); 
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
