using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Bunny/Player Stats")]
public class PlayerStats : ScriptableObject
{
    public float moveSpeed = 6f;
    [Range(0f, 1f)] public float moveDeadzone = 0.15f;
    public float jumpSpeed = 8f;
    public float doubleJumpSpeed = 6f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;
    public int maxHp = 3;
    public int hurtDamage = 1;
    public int healAmount = 1;
    public int blinkCount = 10;
    public float blinkInterval = 0.2f;
    public float fallDeathY = -3f;
}
