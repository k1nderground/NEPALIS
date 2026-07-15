using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using YG;

public class MainMenuScript : MonoBehaviour 
{
    [SerializeField] Animator anim;

    [SerializeField] Button level1;
    [SerializeField] Button level2;
    [SerializeField] Button level3;
    [SerializeField] Button level4;
    [SerializeField] Button level5;
    [SerializeField] string save;

    void Start(){
        save = PlayerPrefs.GetString("save");
        string[] saveA = save.Split(' ');
        if(saveA[0] == "1"){
            level2.interactable = true;
        }
        if(saveA[1] == "1"){
            level3.interactable = true;
        }
        if(saveA[2] == "1"){
            level4.interactable = true;
        }
        if(saveA[3] == "1"){
            level5.interactable = true;
        }
    }

    public void openLevels(){
        anim.Play("OpenLevelsList");
    }

    public void goToLevel(int level){
        YG2.InterstitialAdvShow();
        string levelname = "level_"+level;
        SceneManager.LoadScene(levelname);
    }
}