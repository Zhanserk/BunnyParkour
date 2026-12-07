using UnityEngine;
[CreateAssetMenu(fileName = "HedgehogStats" , menuName = "Bunny/Hedgehog Stats")]
public class HedgehogStats : ScriptableObject


{

    public float veiwRange = 10f;
    public float fov = 120f;
    public float aimTime = 0.8f;
    public float cooldown = 1f;

    public float turnSpeed = 10f;

    public float speedNeedle = 6f;
    public float lifetimeNeedle = 3f;



}
