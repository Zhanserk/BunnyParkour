using UnityEngine;

[CreateAssetMenu(fileName = "PlatformStats", menuName = "Bunny/Platform Stats")]
public class PlatformStats : ScriptableObject
{
    [Header("Jump pad")]
    public float padSpeed = 12f;
    public float squashTime = 0.3f;
}
