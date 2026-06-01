using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UiSystem : MonoBehaviour{
    [SerializeField] GameObject LosePanel;
    [SerializeField] GameObject PausePanel;
    [SerializeField] GameObject WinPanel;

    [SerializeField] bool isPaused;

    void Start(){
        PausePanel.SetActive(false);
        LosePanel.SetActive(false);
        WinPanel.SetActive(false);
        isPaused = false;
    }

    public void showLose(){
        LosePanel.SetActive(true);
    }

    public void showWin(){
        WinPanel.SetActive(true);
    }

    void Update(){
        if(Input.GetKeyDown(KeyCode.Escape)){
            togglePause();
        }
    }

    public void togglePause(){
        isPaused = !isPaused;

        if(isPaused){
            PausePanel.SetActive(true);
        }
        else{
            PausePanel.SetActive(false);
        }
    }

    public void toMainMenu(){
        SceneManager.LoadScene("MainMenu");
    }

    public void restartLevel(){
        string level = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(level);
    }
}