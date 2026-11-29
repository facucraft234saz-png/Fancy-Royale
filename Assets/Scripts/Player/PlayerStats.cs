
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("CLASS DATABASE")]
    [Tooltip("Base de datos que contiene todas las clases del juego. " +
             "Se utiliza para recuperar la clase guardada en el menú principal.")]
    [SerializeField] private PlayerArchetypeDatabase archetypeDatabase;

    [Header("FALLBACK CLASS")]
    [Tooltip("Clase alternativa que se utilizará si no se encuentra " +
             "la clase guardada. Por ejemplo: Human.")]
    [SerializeField] private PlayerArchetype fallbackArchetype;

    [Header("CURRENT CLASS")]
    [Tooltip("Arquetipo que está utilizando actualmente el jugador. " +
             "Se asigna automáticamente al iniciar Gameplay.")]
    [SerializeField] private PlayerArchetype playerArchetype;

    [Header("CURRENT STATS")]
    [Tooltip("Velocidad horizontal actual del jugador.")]
    [SerializeField] private float moveSpeed;

    [Tooltip("Rapidez con la que alcanza su velocidad de movimiento.")]
    [SerializeField] private float acceleration;

    [Tooltip("Rapidez con la que se detiene cuando deja de moverse.")]
    [SerializeField] private float deceleration;

    [Tooltip("Gravedad aplicada al Rigidbody2D.")]
    [SerializeField] private float gravity;

    [Tooltip("Fuerza vertical de salto.")]
    [SerializeField] private float jumpForce;

    [Tooltip("Cantidad máxima de saltos.")]
    [SerializeField] private int maxJumps;

    [Tooltip("Vida máxima del personaje.")]
    [SerializeField] private int maxHealth;

    [Tooltip("Escudo máximo del personaje.")]
    [SerializeField] private int maxShield;

    [Header("CURRENT VITALS")]
    [Tooltip("Vida actual del personaje.")]
    [SerializeField] private int currentHealth;

    [Tooltip("Escudo actual del personaje.")]
    [SerializeField] private int currentShield;

    [Header("EQUIPPED MODIFIERS")]
    [Tooltip("Modificadores de estadísticas que afectan al personaje. " +
             "Puedes añadir aquí mejoras, objetos o efectos.")]
    [SerializeField]
    private List<PlayerStatModifier> activeModifiers =
        new List<PlayerStatModifier>();

    // Propiedades de lectura para que otros scripts
    // puedan consultar las estadísticas sin modificarlas directamente.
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

    private const string CLASS_KEY = "Player_Class_ID";

    private void Awake()
    {
        // Primero intentamos recuperar la clase guardada.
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

        // Calculamos las estadísticas iniciales.
        RecalculateStats();

        // Al comenzar la partida, la vida y el escudo
        // se establecen en sus valores máximos.
        currentHealth = maxHealth;
        currentShield = maxShield;

        Debug.Log(
            "ESTADÍSTICAS CARGADAS: " +
            playerArchetype.archetypeName +
            " | VELOCIDAD: " + moveSpeed +
            " | SALTO: " + jumpForce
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

        // Si no se pudo recuperar la clase guardada,
        // utilizamos la clase alternativa.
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

        // MANTENER VITALES DENTRO DE LOS LÍMITES
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        currentShield = Mathf.Clamp(currentShield, 0, maxShield);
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
        if (damage <= 0)
            return;

        int remainingDamage = damage;

        int shieldDamage = Mathf.Min(
            currentShield,
            remainingDamage
        );

        currentShield -= shieldDamage;
        remainingDamage -= shieldDamage;

        currentHealth = Mathf.Max(
            0,
            currentHealth - remainingDamage
        );

        Debug.Log(
            "VIDA: " + currentHealth +
            " | ESCUDO: " + currentShield
        );

        if (currentHealth <= 0)
        {
            Debug.Log("EL JUGADOR HA MUERTO.");
        }
    }
}
