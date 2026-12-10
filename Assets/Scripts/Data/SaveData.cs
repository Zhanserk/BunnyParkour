using System;

[Serializable]
public class SaveData
{
    public int version = 1;
    public int unlockedLevel = 1;
    public float[] bestTimes = new float[3];
    public float musicVolume = 0.8f;
    public string language = "kk";   // Assignment 14-15: kk / ru / en, в старом save.json поля нет -> kk
    public float sfxVolume = 1f;   // Assignment 12: громкость эффектов; в старом save.json поля нет, остаётся 1 (не тишина)
}
