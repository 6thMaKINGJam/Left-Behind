using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PigController : MonoBehaviour
{
    [SerializeField] private float chaseSpeed= 8f; 

    public int atk;
    public float attackDelay = 0.4f; //공격 유예 

    //public string atkSound; 
    private Animator animator; 

    public bool isChasing; 
    public bool isAlarmOn; 
    public static System.Action OnGlobalAlarm; //모든 몬스터가 듣는 알람 방송 채널

  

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
    
    }

    private void OnEnable(){
        OnGlobalAlarm += ActivateAlarm; 
    }
    private void OnDisable() {
        OnGlobalAlarm -= ActivateAlarm; 
    }

    private void ActivateAlarm(){
        if(!isChasing){
            StartCoroutine(ChasePlayerRoutine()); 
            Debug.Log($"{gameObject.name}: 알람이 울려 돼지를 깨웠습니다."); 

        }
       
        //애니메이션 추가하기 
    }

    private IEnumerator ChasePlayerRoutine(){
        isChasing = true; 
        isAlarmOn = true; 

        float duration = 1f; 
        float timer = 0f;

        while(timer < duration){
            if(PlayerController.Instance != null){
                Vector3 targetPos = PlayerController.Instance.transform.position; 

                transform.position = Vector3.MoveTowards(
                    transform.position, targetPos, chaseSpeed * Time.deltaTime
                );
            }
            timer += Time.deltaTime; 
            yield return null; //다음 프레임까지 대기 
        }

        isChasing = false; 
        isAlarmOn = false; 
        Debug.Log($"{gameObject.name} : 돼지 다시 자 "); 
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
