using UnityEngine;

public class Game : MonoBehaviour{
    
    [SerializeField] UiSystem ui;

    public void win(){
        Debug.Log("YOU WIN!!!");
        ui.showWin();
    }

    public void lose(){
        Debug.Log("YOU LOSE!!!");
        ui.showLose();
    }
}