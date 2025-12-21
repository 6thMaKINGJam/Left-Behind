using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] //인스펙터창에 public 변수 강제로 띄우기 
public class Sound{
    public string name; 
    public AudioClip clip; //사운드 파일 
    private AudioSource source; //사운드 플레이어 
    
    public float volume; 
    public bool loop; 

    public void SetSource(AudioSource _source){
        source=_source; 
        source.clip = clip; 
        source.loop = loop;
        source.volume=volume;

        source.spatialBlend =0f; 
        source.playOnAwake= false; 

    }

    public void Play(){
        source.Play(); 
    }

  

}

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; 
    void Awake(){
        if(instance==null){
            instance = this; 
            DontDestroyOnLoad(gameObject); 
        }
        else{
            Destroy(gameObject); 
            return; 
        }
        Initialize(); 
    }


    [SerializeField]
    public Sound[] sounds; 
    // Start is called before the first frame update
    void Initialize()
    {
        for(int i=0; i<sounds.Length; i++){
            GameObject soundObj = new GameObject("사운드 파일 이름 : "+i+"="+ sounds[i].name); 
            sounds[i].SetSource(soundObj.AddComponent<AudioSource>());
            soundObj.transform.SetParent(this.transform); 
        }

        Debug.Log($"AudioManager ready. sounds={sounds.Length}, listener={FindObjectOfType<AudioListener>() != null}");

    }

    
    public void Play(string _name){
        for(int i=0; i<sounds.Length; i++){
            if(_name == sounds[i].name){

                // 1. 클립이 할당되지 않았는지 확인
            if (sounds[i].clip == null) {
                Debug.LogError($"[AudioManager] '{_name}'의 AudioClip이 비어있습니다!");
                return;
            }

                Debug.Log(_name + " 사운드 재생 시도"); // 로그 추가
                sounds[i].Play(); 
                Debug.Log($"[AudioManager] '{_name}' 재생 시도 성공. (Volume: {sounds[i].volume})");
                return; 
            }
        }
        Debug.LogWarning(_name + " 이름의 사운드를 찾을 수 없습니다."); // 찾지 못했을 때 경고

    }

   
}
