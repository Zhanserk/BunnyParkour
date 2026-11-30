using System.ComponentModel;
using UnityEngine;
[CreateAssetMenu(fileName ="LevelData" , menuName = "Bunny/Level Data")]
public class LevelData : ScriptableObject
{


    public int levelNumber ;
    public string displayName;
    public Vector3 spawnPosition;
    public int carrotsGoal;
    public float parTime;
    


}
