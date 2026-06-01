using UnityEngine;
using UnityEngine.UI;

public class HappinesSystem : MonoBehaviour{
    [SerializeField] int Happiness;
    [SerializeField] Game game;

    public void AddHappiness(){
        Happiness+=1;
        Debug.Log("Happiness = " + Happiness);
    }

    void Update(){
        if(Happiness>=100){
            game.win();
        }
    }
}