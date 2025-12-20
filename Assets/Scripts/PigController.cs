using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PigController : MonoBehaviour
{

    public int atk;
    public float attackDelay = 0.4f; //공격 유예 

    //public string atkSound; 
    private Animator animator; 

    public string AttackSound; 
    public string GuardSound;  //Sound zone 소리 
    //private AudioManager theAudio; 
    
    private Transform player; 
    private bool isSoundZone; 
    private bool isAttackZone; 
    private Vector2 playerPos; 
    private bool isPlayerNear; 
    private float nextAttackTime; 
    private Coroutine attackCoroutine; 

    private string direction ; 

    void Awake(){
        animator = GetComponent<Animator>(); 
        //theAudio = FindObjectOfType<AudioManager>(); 
        
    }

    //구역 감지 
    public void OnPlayerEnterZone(PigZoneType type, Transform p){
        player = p; 
        if(type == PigZoneType.Sound){
            isSoundZone = true; 
            Debug.Log("[Pig] enter SOUND zone"); 
            //소리 구현 
            AudioManager.instance.Play(GuardSound); 
             Debug.Log("소리 나옴"); 
            
        }

        else if(type == PigZoneType.Attack){
            isAttackZone = true; 
            Debug.Log("[Pig] enter ATTACK zone"); 
            //공격 구현 
            if(attackCoroutine==null)
                attackCoroutine = StartCoroutine(AttackLoop()); 
        
            // Debug.Log("[Pig] attacks player"); 

        }
    }
    
    public void OnPlayerExitZone(PigZoneType type, Transform p){
        player = p; 
         if(type == PigZoneType.Sound){
            isSoundZone = false; 
            Debug.Log("[Pig] exit SOUND zone"); 
            
            
        }

        else if(type == PigZoneType.Attack){
            isAttackZone = false; 
            Debug.Log("[Pig] exit ATTACK zone");
          

            if(attackCoroutine!=null){
                StopCoroutine(attackCoroutine); 
                attackCoroutine= null ;
            } 
        }

        if(!isSoundZone && !isAttackZone){
            player = null; 
        }
    }


    //player의 몬스터 기준 좌우 위치에 따라 공격 애니메이션 변환 (flip) 
    //상하 애니메이션은 우선 안만들고 좌우만 생각함 
    private void Flip(){
        Vector3 flip = transform.localScale; 
        if(player.position.x > transform.position.x){       
            flip.x = -Mathf.Abs(flip.x); 
            Debug.Log($"Flip called. playerX={player.position.x}, pigX={transform.position.x}");

        }
            
        else if(player.position.x <=transform.position.x){
            flip.x = Mathf.Abs(flip.x); 
            Debug.Log($"Flip called. playerX={player.position.x}, pigX={transform.position.x}");
        }

        this.transform.localScale = flip; 
       

    }

    IEnumerator AttackLoop(){
        while(isAttackZone && player !=null){
            Flip(); 
            animator.SetTrigger("Attack"); 
            //StartCoroutine(WaitCoroutine());

            
            if(isAttackZone && player != null){
                PlayerStat.instance.Hit(atk); 
                AudioManager.instance.Play(AttackSound); 
                Debug.Log("소리 나옴"); 
            }
            yield return new WaitForSeconds(attackDelay); 
        }
        attackCoroutine = null; 
    }

//     IEnumerator WaitCoroutine(){
//         yield return new WaitForSeconds(attackDelay); 
//         AudioManager.instance.Play(AttackSound); 
//         if(isAttackZone)
//             PlayerStat.instance.Hit(atk); 
//    }

   

}
