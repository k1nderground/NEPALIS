using UnityEngine;
using UnityEngine.UI;

public class RoomLight : MonoBehaviour
{
    [SerializeField] RawImage rawImage;
    [SerializeField] RawImage rawImage2;
    [SerializeField] Texture[] textures;
    [SerializeField] bool isOn;

    void Start(){
        isOn = true;
        turnLight();
    }

    [ContextMenu("Force save")]
    public void turnLight(){
        isOn = !isOn;

        if(isOn){
            rawImage.texture = textures[0]; 
            rawImage2.texture = textures[2];
        }
        else{
            rawImage.texture = textures[1];
            rawImage2.texture = textures[3];
        }
    }

    public bool isLightOn(){
        return isOn;
    }
}
