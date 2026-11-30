
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("CLASS DATABASE")]
    [SerializeField] private PlayerArchetypeDatabase archetypeDatabase;

    [Header("FALLBACK CLASS")]
    [SerializeField] private PlayerArchetype fallbackArchetype;

    [Header("CURRENT CLASS")]
    [SerializeField] private PlayerArchetype playerArchetype;

    [Header("CURRENT STATS")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float gravity;
    [SerializeField] private float jumpForce;

    [SerializeField] private int maxJumps;
    [SerializeField] private int maxHealth;
    [SerializeField] private int maxShield;

    [Header("CURRENT VITALS")]
    [SerializeField] private int currentHealth;
    [SerializeField] private int currentShield;

    [Header("EQUIPPED MODIFIERS")]
    [SerializeField]
    private List<PlayerStatModifier> activeModifiers =
        new List<PlayerStatModifier>();

    // Avisa a la interfaz cuando cambian la vida o el escudo.
    public event Action OnVitalsChanged;

    public PlayerArchetype Archetype => playerArchetype;

    public float MoveSpeed => moveSpeed;
    public float Acceleration => acceleration;
    public float Deceleration => deceleration;
    public float Gravity => gravity;
    public float JumpForce => jumpForce;

    public int MaxJumps => maxJumps;
    public int MaxHealth => maxHealth;
    public int MaxShield => maxShield;

    public int CurrentHealth => currentHealth;
    public int CurrentShield => currentShield;

    public bool IsDead => currentHealth <= 0;

    private const string CLASS_KEY = "Player_Class_ID";

    private void Awake()
    {
        LoadSavedArchetype();

        if (playerArchetype == null)
        {
            Debug.LogError(
                "No se pudo cargar ninguna clase para el jugador. " +
                "Revisa PlayerArchetypeDatabase y Fallback Archetype."
            );

            enabled = false;
            return;
        }

        RecalculateStats();

        // Al comenzar una partida, empieza con sus máximos.
        currentHealth = maxHealth;
        currentShield = maxShield;

        NotifyVitalsChanged();

        Debug.Log(
            "ESTADÍSTICAS CARGADAS: " +
            playerArchetype.archetypeName +
            " | VIDA: " + currentHealth + "/" + maxHealth +
            " | ESCUDO: " + currentShield + "/" + maxShield
        );
    }

    // =====================================
    // CARGAR CLASE GUARDADA
    // =====================================

    private void LoadSavedArchetype()
    {
        string savedId = PlayerPrefs.GetString(CLASS_KEY, "");

        if (!string.IsNullOrEmpty(savedId))
        {
            if (archetypeDatabase != null)
            {
                playerArchetype =
                    archetypeDatabase.GetArchetype(savedId);

                if (playerArchetype != null)
                {
                    Debug.Log(
                        "CLASE RECUPERADA: " +
                        playerArchetype.archetypeName
                    );

                    return;
                }

                Debug.LogWarning(
                    "No se encontró el ID de clase guardado: " +
                    savedId
                );
            }
            else
            {
                Debug.LogWarning(
                    "No se asignó PlayerArchetypeDatabase."
                );
            }
        }

        if (fallbackArchetype != null)
        {
            playerArchetype = fallbackArchetype;

            Debug.Log(
                "UTILIZANDO CLASE ALTERNATIVA: " +
                playerArchetype.archetypeName
            );
        }
    }

    // =====================================
    // RECALCULAR ATRIBUTOS
    // =====================================

    public void RecalculateStats()
    {
        if (playerArchetype == null)
            return;

        float speedAdd = 0;
        float speedMultiplier = 1;

        float accelerationAdd = 0;
        float accelerationMultiplier = 1;

        float decelerationAdd = 0;
        float decelerationMultiplier = 1;

        float gravityAdd = 0;
        float gravityMultiplier = 1;

        float jumpForceAdd = 0;
        float jumpForceMultiplier = 1;

        int jumpsAdd = 0;
        int healthAdd = 0;
        int shieldAdd = 0;

        foreach (PlayerStatModifier modifier in activeModifiers)
        {
            if (modifier == null)
                continue;

            speedAdd += modifier.moveSpeedAdd;
            speedMultiplier *= modifier.moveSpeedMultiplier;

            accelerationAdd += modifier.accelerationAdd;
            accelerationMultiplier *= modifier.accelerationMultiplier;

            decelerationAdd += modifier.decelerationAdd;
            decelerationMultiplier *= modifier.decelerationMultiplier;

            gravityAdd += modifier.gravityAdd;
            gravityMultiplier *= modifier.gravityMultiplier;

            jumpForceAdd += modifier.jumpForceAdd;
            jumpForceMultiplier *= modifier.jumpForceMultiplier;

            jumpsAdd += modifier.maxJumpsAdd;
            healthAdd += modifier.maxHealthAdd;
            shieldAdd += modifier.maxShieldAdd;
        }

        // MOVEMENT
        moveSpeed = Mathf.Max(0.1f,
            (playerArchetype.moveSpeed + speedAdd) * speedMultiplier);

        acceleration = Mathf.Max(0.1f,
            (playerArchetype.acceleration + accelerationAdd) * accelerationMultiplier);

        deceleration = Mathf.Max(0.1f,
            (playerArchetype.deceleration + decelerationAdd) * decelerationMultiplier);

        // PHYSICS
        gravity = Mathf.Max(0.1f,
            (playerArchetype.gravity + gravityAdd) * gravityMultiplier);

        jumpForce = Mathf.Max(0.1f,
            (playerArchetype.jumpForce + jumpForceAdd) * jumpForceMultiplier);

        // PLAYER
        maxJumps = Mathf.Max(1,
            playerArchetype.maxJumps + jumpsAdd);

        maxHealth = Mathf.Max(1,
            playerArchetype.maxHealth + healthAdd);

        maxShield = Mathf.Max(0,
            playerArchetype.maxShield + shieldAdd);

        // Si un máximo disminuye, los valores actuales no pueden superarlo.
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        currentShield = Mathf.Clamp(currentShield, 0, maxShield);

        NotifyVitalsChanged();
    }

    // =====================================
    // EQUIPAR MODIFICADOR
    // =====================================

    public void EquipModifier(PlayerStatModifier modifier)
    {
        if (modifier == null)
            return;

        if (activeModifiers.Contains(modifier))
            return;

        activeModifiers.Add(modifier);
        RecalculateStats();

        Debug.Log("MODIFICADOR EQUIPADO: " + modifier.name);
    }

    // =====================================
    // DESEQUIPAR MODIFICADOR
    // =====================================

    public void UnequipModifier(PlayerStatModifier modifier)
    {
        if (modifier == null)
            return;

        if (activeModifiers.Remove(modifier))
        {
            RecalculateStats();

            Debug.Log("MODIFICADOR DESEQUIPADO: " + modifier.name);
        }
    }

    // =====================================
    // RECIBIR DAÑO
    // =====================================

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead)
            return;

        int remainingDamage = damage;

        // Primero recibe el daño el escudo.
        int shieldDamage = Mathf.Min(
            currentShield,
            remainingDamage
        );

        currentShield -= shieldDamage;
        remainingDamage -= shieldDamage;

        // El daño restante afecta a la vida.
        currentHealth = Mathf.Max(
            0,
            currentHealth - remainingDamage
        );

        NotifyVitalsChanged();

        Debug.Log(
            "VIDA: " + currentHealth + "/" + maxHealth +
            " | ESCUDO: " + currentShield + "/" + maxShield
        );

        if (IsDead)
        {
            Debug.Log("EL JUGADOR HA MUERTO.");
        }
    }

    // =====================================
    // RECUPERAR VIDA
    // =====================================

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        NotifyVitalsChanged();

        Debug.Log(
            "VIDA RESTAURADA: " +
            currentHealth + "/" + maxHealth
        );
    }

    // =====================================
    // RECUPERAR ESCUDO
    // =====================================

    public void RestoreShield(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        currentShield = Mathf.Min(
            maxShield,
            currentShield + amount
        );

        NotifyVitalsChanged();

        Debug.Log(
            "ESCUDO RESTAURADO: " +
            currentShield + "/" + maxShield
        );
    }

    // =====================================
    // AVISAR A LA INTERFAZ
    // =====================================

    private void NotifyVitalsChanged()
    {
        OnVitalsChanged?.Invoke();
    }
}
