using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("BASE DE CLASES")]
    [SerializeField] private PlayerArchetypeDatabase archetypeDatabase;

    [Header("CLASE ALTERNATIVA")]
    [SerializeField] private PlayerArchetype fallbackArchetype;

    [Header("CLASE ACTUAL")]
    [SerializeField] private PlayerArchetype playerArchetype;

    [Header("ATRIBUTOS ACTUALES")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    [SerializeField] private float gravity;
    [SerializeField] private float jumpForce;

    [SerializeField] private int maxJumps;
    [SerializeField] private int maxHealth;
    [SerializeField] private int maxShield;

    [Header("VIDA Y ESCUDO ACTUALES")]
    [SerializeField] private int currentHealth;
    [SerializeField] private int currentShield;

    [Header("ITEMS EQUIPADOS")]
    [Tooltip("Items que modifican actualmente los atributos del jugador.")]
    [SerializeField]
    private List<PlayerItem> equippedItems = new List<PlayerItem>();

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

        currentHealth = maxHealth;
        currentShield = maxShield;

        NotifyVitalsChanged();

        Debug.Log(
            "ESTADISTICAS CARGADAS: " +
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

        float speedAdd = 0f;
        float speedPercent = 0f;

        float accelerationAdd = 0f;
        float accelerationPercent = 0f;

        float decelerationAdd = 0f;
        float decelerationPercent = 0f;

        float gravityAdd = 0f;
        float gravityPercent = 0f;

        float jumpForceAdd = 0f;
        float jumpForcePercent = 0f;

        int jumpsAdd = 0;
        int healthAdd = 0;
        int shieldAdd = 0;

        // =================================
        // LEER MEJORAS DE LOS ITEMS
        // =================================

        foreach (PlayerItem item in equippedItems)
        {
            if (item == null || item.Upgrades == null)
                continue;

            foreach (PlayerItemUpgrade upgrade in item.Upgrades)
            {
                if (upgrade == null)
                    continue;

                // Nunca aceptar cantidades negativas.
                float amount = Mathf.Max(0f, upgrade.amount);

                if (amount <= 0f)
                    continue;

                bool isPercentage =
                    upgrade.valueType == PlayerItemValueType.Porcentaje;

                // ---------------------------------
                // ITEMS BASICOS
                // ---------------------------------

                if (item.ItemType == PlayerItemType.Basico)
                {
                    switch (upgrade.stat)
                    {
                        case PlayerItemStat.Velocidad:
                            if (isPercentage)
                                speedPercent += amount;
                            else
                                speedAdd += amount;
                            break;

                        case PlayerItemStat.Aceleracion:
                            if (isPercentage)
                                accelerationPercent += amount;
                            else
                                accelerationAdd += amount;
                            break;

                        case PlayerItemStat.Desaceleracion:
                            if (isPercentage)
                                decelerationPercent += amount;
                            else
                                decelerationAdd += amount;
                            break;

                        case PlayerItemStat.Gravedad:
                            if (isPercentage)
                                gravityPercent += amount;
                            else
                                gravityAdd += amount;
                            break;

                        case PlayerItemStat.FuerzaSalto:
                            if (isPercentage)
                                jumpForcePercent += amount;
                            else
                                jumpForceAdd += amount;
                            break;

                        case PlayerItemStat.SaltosMaximos:
                            jumpsAdd += Mathf.CeilToInt(amount);
                            break;
                    }
                }

                // ---------------------------------
                // ARMADURAS
                // ---------------------------------

                else if (item.ItemType == PlayerItemType.Armadura)
                {
                    switch (upgrade.stat)
                    {
                        case PlayerItemStat.VidaMaxima:
                            healthAdd += Mathf.CeilToInt(amount);
                            break;

                        case PlayerItemStat.EscudoMaximo:
                            shieldAdd += Mathf.CeilToInt(amount);
                            break;
                    }
                }
            }
        }

        // =================================
        // MOVIMIENTO
        // =================================

        moveSpeed = CalculatePositiveStat(
            playerArchetype.moveSpeed,
            speedAdd,
            speedPercent
        );

        acceleration = CalculatePositiveStat(
            playerArchetype.acceleration,
            accelerationAdd,
            accelerationPercent
        );

        deceleration = CalculatePositiveStat(
            playerArchetype.deceleration,
            decelerationAdd,
            decelerationPercent
        );

        // =================================
        // FISICA
        // =================================

        gravity = CalculatePositiveStat(
            playerArchetype.gravity,
            gravityAdd,
            gravityPercent
        );

        jumpForce = CalculatePositiveStat(
            playerArchetype.jumpForce,
            jumpForceAdd,
            jumpForcePercent
        );

        // =================================
        // ATRIBUTOS ENTEROS
        // =================================

        maxJumps = Mathf.Max(
            1,
            playerArchetype.maxJumps + jumpsAdd
        );

        maxHealth = Mathf.Max(
            1,
            playerArchetype.maxHealth + healthAdd
        );

        maxShield = Mathf.Max(
            0,
            playerArchetype.maxShield + shieldAdd
        );

        // Evitar superar los nuevos máximos.
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        currentShield = Mathf.Clamp(currentShield, 0, maxShield);

        NotifyVitalsChanged();
    }

    // =====================================
    // CALCULAR ATRIBUTO CON BONIFICACIONES
    // =====================================

    private float CalculatePositiveStat(
        float baseValue,
        float flatBonus,
        float percentageBonus)
    {
        float result = (baseValue + flatBonus) *
                       (1f + percentageBonus / 100f);

        return Mathf.Max(0.1f, result);
    }

    // =====================================
    // EQUIPAR ITEM
    // =====================================

    public void EquipItem(PlayerItem item)
    {
        if (item == null)
            return;

        equippedItems.Add(item);

        RecalculateStats();

        Debug.Log(
            "ITEM EQUIPADO: " + item.ItemName +
            " | TIPO: " + item.ItemType
        );
    }

    // =====================================
    // DESEQUIPAR ITEM
    // =====================================

    public void UnequipItem(PlayerItem item)
    {
        if (item == null)
            return;

        if (equippedItems.Remove(item))
        {
            RecalculateStats();

            Debug.Log(
                "ITEM DESEQUIPADO: " + item.ItemName
            );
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

        NotifyVitalsChanged();

        Debug.Log(
            "VIDA: " + currentHealth + "/" + maxHealth +
            " | ESCUDO: " + currentShield + "/" + maxShield
        );

        if (IsDead)
            Debug.Log("EL JUGADOR HA MUERTO.");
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
    }

    // =====================================
    // RESTAURAR VITALES AL MAXIMO
    // =====================================

    public void FillVitalsToMaximum()
    {
        currentHealth = maxHealth;
        currentShield = maxShield;

        NotifyVitalsChanged();
    }

    // =====================================
    // ACTUALIZAR INTERFAZ
    // =====================================

    private void NotifyVitalsChanged()
    {
        OnVitalsChanged?.Invoke();
    }
}