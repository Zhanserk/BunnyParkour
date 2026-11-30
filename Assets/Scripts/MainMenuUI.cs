using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] Button[] levelButtons;


    void Start()
    {
        SaveSystem.Load();
        for(int i = 0 ; i < levelButtons.Length ; i++)
        {
            levelButtons[i].interactable = (i+1 <= SaveSystem.Data.unlockedLevel);

        }



    }

    public void PlayLevel(int number)
    {
        SceneManager.LoadScene(number);
    }


}

