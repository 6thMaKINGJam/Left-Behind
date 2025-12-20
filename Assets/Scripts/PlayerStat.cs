using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStat : MonoBehaviour
{

    public static PlayerStat instance; 
    public int hp; 
    public int currentHp; 
    public int mp; 
    public int currentMp; 
    public int atk; //공격력
    public int def; //방어력..
    public string dmgSound; 


    
    // Start is called before the first frame update
    void Start()
    {
        instance = this; 
        hp=currentHp; 

    }
    public void Hit(int _enemyAtk){
        int dmg; 
        if(def >=_enemyAtk) //플레이어의 방어력이 몬스터 공격보다 클 경우 데미지 1만 먹기 
            dmg=1; 
        else 
            dmg = _enemyAtk - def ; 
        currentHp -= dmg; 

        if(currentHp<=0)
            Debug.Log("체력 0 미만, 게임 오버 "); 

        //타격 오디오 넣기 


        //타격 메시지 띄우기 
    
        StartCoroutine(HitCoroutine()); 
        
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
