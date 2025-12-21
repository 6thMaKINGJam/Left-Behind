using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable] 
public class Sound {
    public string name; 
    public AudioClip clip; 
    private AudioSource source; 
    
    public float volume; 
    public bool loop; 

    public void SetSource(AudioSource _source) {
        source = _source; 
        source.clip = clip; 
        source.loop = loop;
        source.volume = volume;

        source.spatialBlend = 0f; 
        source.playOnAwake = false; 
    }

    public void Play() {
        if (source != null) source.Play(); 
    }

    // 추가된 Stop 함수
    public void Stop() {
        if (source != null) source.Stop();
    }
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance; 
    
    [SerializeField]
    public Sound[] sounds; 

    void Awake() {
        if (instance == null) {
            instance = this; 
            DontDestroyOnLoad(gameObject); 
        }
        else {
            Destroy(gameObject); 
            return; 
        }
        Initialize(); 
    }

    void Initialize() {
        for (int i = 0; i < sounds.Length; i++) {
            GameObject soundObj = new GameObject("사운드_" + sounds[i].name); 
            sounds[i].SetSource(soundObj.AddComponent<AudioSource>());
            soundObj.transform.SetParent(this.transform); 
        }
    }

    // 재생 함수
    public void Play(string _name) {
        for (int i = 0; i < sounds.Length; i++) {
            if (_name == sounds[i].name) {
                if (sounds[i].clip == null) return;
                sounds[i].Play(); 
                return; 
            }
        }
    }

    // 완성된 정지 함수
    public void Stop(string _name) {
        for (int i = 0; i < sounds.Length; i++) {
            if (_name == sounds[i].name) {
                sounds[i].Stop();
                return; 
            }
        }
    }

    public void StopAll() 
    {
        for (int i = 0; i < sounds.Length; i++) 
        {
            sounds[i].Stop();
        }
    }
}