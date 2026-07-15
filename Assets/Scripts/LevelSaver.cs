using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSaver : MonoBehaviour
{
    [SerializeField] string savedata;
    [SerializeField] string[] savearray;

    void Start(){
        if(!PlayerPrefs.HasKey("save")){
            PlayerPrefs.SetString("save", "0 0 0 0 0");
        }

        savedata = PlayerPrefs.GetString("save");
        savearray = savedata.Split(' ');
    }

    public void save(){
        string temp = SceneManager.GetActiveScene().name;
        string[] tempA = temp.Split('_');

        int index = int.Parse(tempA[1])-1;

        if(index>=0){
        savearray[index] = "1";

        savedata = string.Join(" ", savearray);

        PlayerPrefs.SetString("save", savedata);
        PlayerPrefs.Save();
        Debug.Log("Статус сохранений: " + savedata);
        }
    }

    [ContextMenu("Force save")]
    private void ForceSave()
    {
        PlayerPrefs.SetString("save", savedata);
        PlayerPrefs.Save();
        Debug.Log("Статус сохранений: " + savedata);
    }

    [ContextMenu("Save delete")]
    private void DeleteSave()
    {
        PlayerPrefs.SetString("save", "0 0 0 0 0");
        PlayerPrefs.Save();
        Debug.Log("Статус сохранений: " + savedata);
    }
}