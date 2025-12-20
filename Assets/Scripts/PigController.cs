using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PigController : MonoBehaviour
{
    [SerializeField] private float chaseSpeed= 8f; 

    public int atk;
    public float attackDelay = 0.4f;

    private Animator animator;

    public bool isChasing;
    public bool isAlarmOn;
    public static System.Action OnGlobalAlarm;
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

    public string AttackSound;
    public string GuardSound;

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

        float duration = 1f;
        float timer = 0f;

        while (timer < duration) {
            if (PlayerController.Instance != null) {
                Vector3 targetPos = PlayerController.Instance.transform.position;
                Vector3 moveDir = (targetPos - transform.position).normalized;

                // ★ 추가: 추격 중에도 플레이어 방향에 맞춰 좌우 반전(Flip) 수행
                UpdateFacingDirection(targetPos);

                if (animator != null) {
                    animator.SetFloat("DirX", moveDir.x);
                    animator.SetFloat("DirY", moveDir.y);
                }

                transform.position = Vector3.MoveTowards(
                    transform.position, targetPos, chaseSpeed * Time.deltaTime
                );
            }
            timer += Time.deltaTime;
            yield return null;
        }

        if (animator != null) animator.SetBool("Run", false);
        isChasing = false;
        isAlarmOn = false;
    }

    // 공용으로 사용할 수 있게 방향 전환 로직을 분리합니다.
    private void UpdateFacingDirection(Vector3 targetPosition) {
        Vector3 flip = transform.localScale;
        if (targetPosition.x > transform.position.x) {
            flip.x = -Mathf.Abs(flip.x); // 오른쪽을 봄
        }
        else {
            flip.x = Mathf.Abs(flip.x);  // 왼쪽을 봄
        }
        transform.localScale = flip;
    }

    public void OnPlayerEnterZone(PigZoneType type, Transform p) {
        player = p;
        if (type == PigZoneType.Sound) {
            isSoundZone = true;
            AudioManager.instance.Play(GuardSound);
        }
        else if (type == PigZoneType.Attack) {
            isAttackZone = true;
            if (attackCoroutine == null)
                attackCoroutine = StartCoroutine(AttackLoop());
        }
    }

    public void OnPlayerExitZone(PigZoneType type, Transform p) {
        if (type == PigZoneType.Sound) {
            isSoundZone = false;
        }
        else if (type == PigZoneType.Attack) {
            isAttackZone = false;
            if (attackCoroutine != null) {
                StopCoroutine(attackCoroutine);
                attackCoroutine = null;
            }
        }
        if (!isSoundZone && !isAttackZone) player = null;
    }

    private void Flip() {
        if (player == null) return;

        Vector3 flip = transform.localScale;
        // 플레이어 방향에 따른 좌우 반전
        if (player.position.x > transform.position.x) {
            flip.x = -Mathf.Abs(flip.x);
        }
        else {
            flip.x = Mathf.Abs(flip.x);
        }
        this.transform.localScale = flip;

        // ★ 공격 시에도 방향 파라미터 업데이트 
        Vector2 attackDir = (player.position - transform.position).normalized;
        if (animator != null) {
            animator.SetFloat("DirX", attackDir.x);
            animator.SetFloat("DirY", attackDir.y);
        }
    }

    IEnumerator AttackLoop() {
        while (isAttackZone && player != null) {
            Flip();
            
            // ★ Attack 트리거 실행
            if (animator != null) animator.SetTrigger("Attack");

            // 공격 판정 및 소리
            PlayerStat.instance.Hit(atk);
            AudioManager.instance.Play(AttackSound);

            yield return new WaitForSeconds(attackDelay);
        }
        attackCoroutine = null;
    }
}