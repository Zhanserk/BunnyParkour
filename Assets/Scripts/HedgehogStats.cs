using UnityEngine;

[CreateAssetMenu(fileName = "HedgehogStats" , menuName = "Bunny/Hedgehod Stats ")]

public class HedgehogStats : ScriptableObject
{

    public float viewRange = 10f;
    public float fov = 120f;
    public float aimTime = 0.8f;
    public float cooldown = 1f;

    public float turnSpeed = 10f;



    

}
