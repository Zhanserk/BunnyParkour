using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] LevelData data;
    [SerializeField] PlayerController controller;

    [SerializeField] Transform player;
    [SerializeField] TMP_Text levelText;

    float timer;


    void Awake()
    {
        levelText.text = data.displayName;
        player.position = data.spawnPosition;
        controller.SetCarrotGoal(data.carrotsGoal);

        Debug.Log(JsonUtility.ToJson(new SaveData(), true));

            SaveSystem.Load();                                                   // ВРЕМЕННО
    Debug.Log("громкость из файла: " + SaveSystem.Data.musicVolume);     // ВРЕМЕННО
    SaveSystem.Data.musicVolume = 0.5f;                                  // ВРЕМЕННО
    SaveSystem.Save();                                                   // ВРЕМЕННО

    levelText.text = data.displayName;
    player.position = data.spawnPosition;
    controller.SetCarrotGoal(data.carrotsGoal);




    }
    void Update()
    {
     timer += Time.deltaTime;

    }
    

}
