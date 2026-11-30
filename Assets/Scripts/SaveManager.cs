using TMPro;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    void OnApplicationPause(bool paused)
    {
        if(paused == true)
        {
            SaveSystem.Save();
        }
    }

     void OnApplicationQuit() {
        SaveSystem.Save();
        
        Debug.Log("сохранил при выходе");   
    
        
    }
}
