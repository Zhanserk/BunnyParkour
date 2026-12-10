using UnityEngine;
using System.IO;
using System;

[Serializable]
public class SaveSystem 
{
    public static SaveData Data = new SaveData();
    static string FilePath => Path.Combine(Application.persistentDataPath , "save.json");

    static string TmpPath => Path.Combine(Application.persistentDataPath , "save.tmp");

     
     public static void Save()
    {
        string json = JsonUtility.ToJson(Data , true);
        // File.WriteAllText(FilePath , json);
        File.WriteAllText(TmpPath , json);
        if (File.Exists(FilePath))
        {
            File.Replace(TmpPath , FilePath , null);

        }
        else
        {
            File.Move(TmpPath , FilePath);
            
        }
        Debug.Log("Сохр в"  + FilePath);


    }



    public static void Load()
    {
        if (!File.Exists(FilePath))
        {
            Data = new SaveData();
            return;

        }

        try
        {
            string json = File.ReadAllText(FilePath);
            Data  =JsonUtility.FromJson<SaveData>(json);
            if(Data == null) Data = new SaveData();

        }
        catch(Exception e)
        {
            Debug.LogWarning("Сломанный save.json: " + e.Message);
            Data = new SaveData();


            
        }
        
        Fix();



    }

    static void Fix()
    {
        if(Data.bestTimes == null || Data.bestTimes.Length != 3)
        {
            Data.bestTimes= new float[3];

        }

        Data.unlockedLevel = Mathf.Clamp(Data.unlockedLevel , 1 , 3);
        Data.musicVolume = Mathf.Clamp01(Data.musicVolume);
        
    }


}
