using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class PlayerStat : MonoBehaviour
{

    public static PlayerStat instance; 
    public Slider hpSlider; 
    public int maxHP; //max hp 
    public int currentHP;  //현재 hp 
    private float hp ;
    public int atk; //공격력
    public int def; //방어력..
    public string dmgSound; 
    private bool isOver = false ; 


    
    // Start is called before the first frame update
    void Awake()
    {
    
        if(instance == null)
            instance = this; 

        else Destroy(gameObject);

    }

    void Start(){
        hpSlider.value=(float)currentHP/(float)maxHP;
    }

    public void Update(){
        
        if(isOver){
            return; 
        }

        HandleHP(); 
        
        if(currentHP<=0) {
            GameOver();
            isOver = true; 
        }
        
           


    }
    public void Hit(int _enemyAtk){
        int dmg; 
        if(def >=_enemyAtk) //플레이어의 방어력이 몬스터 공격보다 클 경우 데미지 1만 먹기 
            dmg=1; 
        else 
            dmg = _enemyAtk - def ; 
        currentHP -= dmg; 

        if(currentHP<=0)
            Debug.Log("체력 0 미만, 게임 오버 "); 

        //타격 오디오 넣기 
        //딴데서 넣음 


    
        StartCoroutine(HitCoroutine()); 
        

   }

   void HandleHP(){
    hp = (float)currentHP/(float)maxHP;
    hpSlider.value = Mathf.Lerp(hpSlider.value, hp, Time.deltaTime*5f); 
   }

   private void GameOver(){

    Debug.Log("game over"); 
  }


   IEnumerator HitCoroutine(){
        Color color = GetComponent<SpriteRenderer>().color; 
        color.a =0; 
        GetComponent<SpriteRenderer>().color = color; 
        yield return new WaitForSeconds(0.1f); 
        color.a =1f; 
        GetComponent<SpriteRenderer>().color = color; 
        yield return new WaitForSeconds(0.1f); 
        color.a =0; 
        GetComponent<SpriteRenderer>().color = color; 
        yield return new WaitForSeconds(0.1f); 
        color.a =1f; 
        GetComponent<SpriteRenderer>().color = color; 
        yield return new WaitForSeconds(0.1f); 
        color.a =0; 
        GetComponent<SpriteRenderer>().color = color; 
        yield return new WaitForSeconds(0.1f); 
        color.a =1f; 
        GetComponent<SpriteRenderer>().color = color; 
   }


    
}
