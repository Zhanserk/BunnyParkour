using System;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [SerializeField] Button[] levelButtons;

    [SerializeField] Slider musicSlider;
    [SerializeField] AudioSource music;


    void Awake()
    {
        SaveSystem.Load();
    }

    void Start()
    {
        musicSlider.value = SaveSystem.Data.musicVolume;


        for(int i = 0 ; i < levelButtons.Length ; i++)
        {
            levelButtons[i].interactable = (i+1 <= SaveSystem.Data.unlockedLevel);

        }



    }

    public void PlayLevel(int number)
    {
        SceneManager.LoadScene(number);
    }

    public void OnMusicChanged(float value)
    {
        SaveSystem.Data.musicVolume = value;
        SaveSystem.Save();
        music.volume = value;
        
        

        
    }


}

