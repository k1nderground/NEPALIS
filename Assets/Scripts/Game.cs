using UnityEngine;

public class Game : MonoBehaviour{
    
    [SerializeField] UiSystem ui;
    [SerializeField] AudioClip[] audios;
    [SerializeField] AudioSource src;
    [SerializeField] LevelSaver lvl;
    [SerializeField] HoldPhone p;


    public void win(){
        p.dropPhone();
        Debug.Log("YOU WIN!!!");
        src.PlayOneShot(audios[0]);
        lvl.save();
        ui.showWin();
    }

    public void lose(){
        Debug.Log("YOU LOSE!!!");
        src.PlayOneShot(audios[1]);
        ui.showLose();
    }
}