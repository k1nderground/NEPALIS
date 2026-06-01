using UnityEngine;
using UnityEngine.UI;

public class HoldPhone : MonoBehaviour{

    [Header("Connections")]
    [SerializeField] HappinesSystem happinesSystem;
    [SerializeField] Game game;
    [SerializeField] RoomLight roomLight;
    [SerializeField] Animator anim;

    [Header("Variables")]
    [SerializeField] float HoldingTime;
    [SerializeField] float HoldingOnce;
    [SerializeField] bool isHolding;
    

    void Start(){
        HoldingTime = 0f;
    }

    void Update(){
        if(Input.GetKeyDown(KeyCode.Space)){
            anim.Play("PhoneUp");
        }
        if(Input.GetKey(KeyCode.Space)){
            isHolding = true;
        }
        else{
            if(isHolding){
                isHolding = false;
                anim.Play("PhoneDown");
            }
        }

        if(isHolding){
            if(roomLight.isLightOn()){
                game.lose();
            }
            HoldingTime+=Time.deltaTime;
            if(HoldingTime>HoldingOnce){
                happinesSystem.AddHappiness();
                HoldingTime = 0f;
            }
        }
    }
}