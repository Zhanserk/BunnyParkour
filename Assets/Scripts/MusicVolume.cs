using System;
using UnityEngine;

public class MusicVolume : MonoBehaviour
{

    void Start()
    {
        GetComponent<AudioSource>().volume = SaveSystem.Data.musicVolume;
        Debug.Log("MusicVolume на " + gameObject.name + ": " + SaveSystem.Data.musicVolume);
    }



}
