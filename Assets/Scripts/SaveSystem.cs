using System.IO;
using UnityEngine;



public  static class SaveSystem 
{
    static string path = Application.persistentDataPath + "/save.json";
    public static SaveData Data = new SaveData();



    public static void Save()
    {
        string json = JsonUtility.ToJson(Data , true);
        File.WriteAllText(path, json);

    }

    public static void Load()
    {
        if (!File.Exists(path))
        {
            Data = new SaveData();
            return;

        }

        try
        {

        string json = File.ReadAllText(path);
        Data = JsonUtility.FromJson<SaveData>(json);


            
        }
        catch
        {
            Data = new SaveData();

            
        }

        if(Data == null || Data.bestTimes == null || Data.bestTimes.Length != 3)
        {
            Data = new SaveData();

        }


    }

    public static void ResetProgress()
    {
        float volume = Data.musicVolume;
        Data = new SaveData();
        Data.musicVolume = volume;
        SaveSystem.Save();
        
    }
}
