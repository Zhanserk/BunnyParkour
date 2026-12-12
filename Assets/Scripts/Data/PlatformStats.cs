using UnityEngine;

[CreateAssetMenu(fileName = "PlatformStats", menuName = "Bunny/Platform Stats")]
public class PlatformStats : ScriptableObject
{
    [Header("Jump pad")]
    public float padSpeed = 12f;
    public float squashTime = 0.3f;

    [Header("Falling platform")]
    public float shakeTime = 0.5f;
    public float fallSpeed = 10f;
    public float fallTime = 1f;
    public float returnTime = 2f;
}
