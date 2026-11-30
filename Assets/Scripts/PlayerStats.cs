using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats" , menuName = "Bunny/Player Stats")]

public class PlayerStats : ScriptableObject
{
    public float playerSpeed = 6f;
    public float playerJumpSpeed = 8f;

    public float fallDeathY = -3f;

    public int  maxHp = 3;

    public int blinkCount = 10;

    public float blinkInterval = 0.2f;





}
