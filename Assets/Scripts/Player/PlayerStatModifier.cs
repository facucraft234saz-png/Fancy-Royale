
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewPlayerModifier",
    menuName = "Medieval Roguelike/Player Stat Modifier"
)]
public class PlayerStatModifier : ScriptableObject
{
    [Header("MOVEMENT")]
    public float moveSpeedAdd;
    public float moveSpeedMultiplier = 1f;

    public float accelerationAdd;
    public float accelerationMultiplier = 1f;

    public float decelerationAdd;
    public float decelerationMultiplier = 1f;

    [Header("PHYSICS")]
    public float gravityAdd;
    public float gravityMultiplier = 1f;

    public float jumpForceAdd;
    public float jumpForceMultiplier = 1f;

    [Header("PLAYER")]
    public int maxJumpsAdd;
    public int maxHealthAdd;
    public int maxShieldAdd;
}
