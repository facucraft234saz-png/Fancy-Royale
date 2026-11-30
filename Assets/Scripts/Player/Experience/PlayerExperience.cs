
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerExperience : MonoBehaviour
{
    [Header("LEVEL CONFIGURATION")]
    [Tooltip("Nivel con el que comienza cada nueva partida.")]
    [SerializeField] private int startingLevel = 1;

    [Tooltip("Experiencia necesaria para subir del nivel inicial al siguiente.")]
    [Min(1)]
    [SerializeField] private int startingRequiredXP = 100;

    [Tooltip("Multiplicador aplicado al requisito de XP después de cada nivel. " +
             "Por ejemplo, 1.5 aumenta el requisito un 50%.")]
    [Min(1f)]
    [SerializeField] private float xpGrowthMultiplier = 1.5f;

    [Tooltip("Nivel máximo que puede alcanzar el jugador durante una partida.")]
    [Min(1)]
    [SerializeField] private int maxLevel = 50;

    [Header("CURRENT RUN - DO NOT SAVE")]
    [Tooltip("Nivel actual de esta partida. Se reinicia al comenzar una nueva.")]
    [SerializeField] private int currentLevel;

    [Tooltip("Experiencia acumulada dentro del nivel actual.")]
    [SerializeField] private int currentXP;

    [Tooltip("Experiencia necesaria para alcanzar el siguiente nivel.")]
    [SerializeField] private int requiredXP;

    [Header("UI REFERENCES")]
    [Tooltip("Imagen de relleno de la barra. Debe tener Image Type = Filled.")]
    [SerializeField] private Image experienceFill;

    [Tooltip("Texto que muestra el nivel actual.")]
    [SerializeField] private TMP_Text levelText;

    [Tooltip("Texto que muestra la experiencia actual y la necesaria.")]
    [SerializeField] private TMP_Text experienceText;

    [Header("DEBUG")]
    [Tooltip("Muestra mensajes en la consola al ganar experiencia o subir de nivel.")]
    [SerializeField] private bool showDebugMessages = true;

    public int CurrentLevel => currentLevel;
    public int CurrentXP => currentXP;
    public int RequiredXP => requiredXP;
    public int MaxLevel => maxLevel;

    public bool IsMaxLevel => currentLevel >= maxLevel;

    private void Awake()
    {
        // Cada instancia comienza una partida desde cero.
        ResetRunProgress();
    }

    // =====================================
    // REINICIAR PROGRESO DE LA PARTIDA
    // =====================================

    public void ResetRunProgress()
    {
        maxLevel = Mathf.Max(1, maxLevel);
        startingLevel = Mathf.Clamp(startingLevel, 1, maxLevel);
        startingRequiredXP = Mathf.Max(1, startingRequiredXP);
        xpGrowthMultiplier = Mathf.Max(1f, xpGrowthMultiplier);

        currentLevel = startingLevel;
        currentXP = 0;

        RecalculateRequiredXP();
        UpdateExperienceUI();

        if (showDebugMessages)
            Debug.Log("PROGRESO DE EXPERIENCIA REINICIADO.");
    }

    // =====================================
    // CALCULAR XP NECESARIA
    // =====================================

    private void RecalculateRequiredXP()
    {
        if (currentLevel >= maxLevel)
        {
            requiredXP = 0;
            return;
        }

        float calculatedXP = startingRequiredXP *
            Mathf.Pow(xpGrowthMultiplier, currentLevel - startingLevel);

        requiredXP = Mathf.Max(1, Mathf.CeilToInt(calculatedXP));
    }

    // =====================================
    // AÑADIR EXPERIENCIA
    // =====================================

    public void AddExperience(int amount)
    {
        if (amount <= 0)
            return;

        if (IsMaxLevel)
            return;

        currentXP += amount;

        if (showDebugMessages)
            Debug.Log("EXPERIENCIA GANADA: +" + amount + " XP");

        // Permite subir varios niveles si se recibe mucha XP.
        while (!IsMaxLevel && currentXP >= requiredXP)
        {
            currentXP -= requiredXP;

            currentLevel++;

            RecalculateRequiredXP();

            if (showDebugMessages)
            {
                Debug.Log(
                    "¡NUEVO NIVEL! NIVEL " + currentLevel
                );
            }
        }

        // Al alcanzar el nivel máximo, no se acumula XP adicional.
        if (IsMaxLevel)
            currentXP = 0;

        UpdateExperienceUI();
    }

    // =====================================
    // ACTUALIZAR BARRA Y TEXTOS
    // =====================================

    private void UpdateExperienceUI()
    {
        if (experienceFill != null)
        {
            experienceFill.fillAmount =
                IsMaxLevel
                ? 1f
                : (float)currentXP / requiredXP;
        }

        if (levelText != null)
        {
            levelText.text = "NIVEL " + currentLevel;
        }

        if (experienceText != null)
        {
            experienceText.text = IsMaxLevel
                ? "NIVEL MÁXIMO"
                : currentXP + " / " + requiredXP + " XP";
        }
    }
}
