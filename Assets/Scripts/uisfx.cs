using UnityEngine;

public class uisfx : MonoBehaviour
{
    [SerializeField] AudioClip[] audios;
    [SerializeField] AudioSource src;

    void Start(){
        src = GetComponent<AudioSource>();
    }

    public void playSound(int i){
        switch(i){
            case 0: src.PlayOneShot(audios[0]); break;
            case 1: src.PlayOneShot(audios[1]); break;
        }
    }
}