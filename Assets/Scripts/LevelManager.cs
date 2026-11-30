using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{

    [SerializeField] LevelData level;
    [SerializeField] Transform player;
    [SerializeField] TMP_Text levelText;

    float time;


    void Awake()
    {
        SaveSystem.Load();
    }


    void Start()
    {


        levelText.text = level.displayName;
        player.position = level.spawnPosition;

        player.GetComponent<PlayerController>().SetCarrotGoal(level.carrotsGoal);
        Debug.Log(JsonUtility.ToJson(new SaveData()));

 
        


    }

    void Update()
    {
        time += Time.deltaTime;
        
    }

    public void Complete()
    {
        int index  = level.levelNumber - 1;
        float best = SaveSystem.Data.bestTimes[index];
        if(best == 0f || time < best)
        {
            SaveSystem.Data.bestTimes[index] = time;

        }
        if(SaveSystem.Data.unlockedLevel < level.levelNumber + 1)
        {
            SaveSystem.Data.unlockedLevel = level.levelNumber + 1;


        }
        
        SaveSystem.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);


    }

    









}
