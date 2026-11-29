
using UnityEngine;

public enum PlayerClassRarity
{
    Comun,
    Rara,
    Epica
    // Futuras rarezas:
    // Legendaria,
    // Mitica,
    // Divina
}

[CreateAssetMenu(
    fileName = "NewPlayerArchetype",
    menuName = "Medieval Roguelike/Player Archetype"
)]
public class PlayerArchetype : ScriptableObject
{
    [Header("IDENTITY")]
    public string archetypeId = "human";
    public string archetypeName = "Human";

    [TextArea(2, 4)]
    public string description;

    [Header("RARITY")]
    public PlayerClassRarity rarity = PlayerClassRarity.Comun;

    [Header("UNLOCK SETTINGS")]
    [Min(0)]
    public int rubyPrice = 100;

    public bool unlockedByDefault = false;

    [Header("UI")]
    public Color classNameColor = Color.white;
    public Sprite classIcon;

    [Header("MOVEMENT")]
    public float moveSpeed = 6f;
    public float acceleration = 30f;
    public float deceleration = 40f;

    [Header("PHYSICS")]
    public float gravity = 3f;
    public float jumpForce = 8f;

    [Header("PLAYER")]
    public int maxJumps = 2;
    public int maxHealth = 5;
    public int maxShield = 2;
}
