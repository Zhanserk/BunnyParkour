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
        


    }
    void Update()
    {
     timer += Time.deltaTime;

    }
    

}
