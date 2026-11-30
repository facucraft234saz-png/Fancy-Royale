
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerClassGacha : MonoBehaviour
{
    [Serializable]
    public class RarityEntry
    {
        public PlayerClassRarity rarity;

        [Min(0f)]
        public float probability = 1f;
    }

    [Header("INITIAL CLASS")]
    [SerializeField] private PlayerArchetype defaultClass;

    [Header("AVAILABLE CLASSES")]
    [SerializeField]
    private List<PlayerArchetype> availableClasses =
        new List<PlayerArchetype>();

    [Header("RARITY PROBABILITIES")]
    [SerializeField]
    private List<RarityEntry> rarityProbabilities =
        new List<RarityEntry>();

    [Header("UI")]
    [SerializeField] private TMP_Text classNameText;
    [SerializeField] private Button rerollButton;

    [Header("GACHA ANIMATION")]
    [SerializeField] private float animationDuration = 3f;
    [SerializeField] private float initialInterval = 0.05f;
    [SerializeField] private float finalInterval = 0.45f;
    [SerializeField] private float slowdownPower = 2.5f;

    [Header("CURRENT SELECTION")]
    [SerializeField] private PlayerArchetype selectedClass;

    private const string CLASS_KEY = "Player_Class_ID";

    private Coroutine rollCoroutine;
    private bool isRolling;

    public PlayerArchetype SelectedClass => selectedClass;
    public bool IsRolling => isRolling;

    private void Start()
    {
        if (rerollButton != null)
            rerollButton.onClick.AddListener(RerollClass);

        UpdateClassDisplay();
    }

    private void OnDestroy()
    {
        if (rerollButton != null)
            rerollButton.onClick.RemoveListener(RerollClass);
    }

    private void OnDisable()
    {
        if (rollCoroutine != null)
        {
            StopCoroutine(rollCoroutine);
            rollCoroutine = null;
        }

        isRolling = false;

        if (rerollButton != null)
            rerollButton.interactable = true;

        UpdateClassDisplay();
    }

    // =====================================
    // INICIAR REROLL
    // =====================================

    public void RerollClass()
    {
        if (isRolling)
            return;

        if (availableClasses.Count == 0)
        {
            Debug.LogError("No hay clases disponibles.");
            return;
        }

        PlayerArchetype winningClass = RollWinningClass();

        if (winningClass == null)
        {
            Debug.LogError("No se pudo obtener una clase válida.");
            return;
        }

        isRolling = true;

        if (rerollButton != null)
            rerollButton.interactable = false;

        rollCoroutine = StartCoroutine(
            PlayRollAnimation(winningClass)
        );
    }

    // =====================================
    // SORTEAR RAREZA Y CLASE GANADORA
    // =====================================

    private PlayerArchetype RollWinningClass()
    {
        float totalWeight = 0f;

        foreach (RarityEntry entry in rarityProbabilities)
        {
            if (entry == null || entry.probability <= 0f)
                continue;

            if (GetClassesByRarity(entry.rarity).Count > 0)
                totalWeight += entry.probability;
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = UnityEngine.Random.Range(
            0f, totalWeight
        );

        foreach (RarityEntry entry in rarityProbabilities)
        {
            if (entry == null || entry.probability <= 0f)
                continue;

            List<PlayerArchetype> matchingClasses =
                GetClassesByRarity(entry.rarity);

            if (matchingClasses.Count == 0)
                continue;

            randomValue -= entry.probability;

            if (randomValue < 0f)
            {
                int randomIndex = UnityEngine.Random.Range(
                    0, matchingClasses.Count
                );

                return matchingClasses[randomIndex];
            }
        }

        return null;
    }

    // =====================================
    // ANIMACIÓN DE LA RULETA
    // =====================================

    private IEnumerator PlayRollAnimation(
        PlayerArchetype winningClass)
    {
        float elapsedTime = 0f;

        float duration = Mathf.Max(0.1f, animationDuration);
        float startInterval = Mathf.Max(0.01f, initialInterval);
        float endInterval = Mathf.Max(startInterval, finalInterval);
        float power = Mathf.Max(0.1f, slowdownPower);

        while (elapsedTime < duration)
        {
            float progress = Mathf.Clamp01(
                elapsedTime / duration
            );

            float slowdown = Mathf.Pow(progress, power);

            float currentInterval = Mathf.Lerp(
                startInterval,
                endInterval,
                slowdown
            );

            ShowRandomClassPreview();

            yield return new WaitForSeconds(currentInterval);

            elapsedTime += currentInterval;
        }

        selectedClass = winningClass;

        UpdateClassDisplay();

        Debug.Log(
            "CLASE OBTENIDA: " +
            selectedClass.archetypeName +
            " | RAREZA: " +
            selectedClass.rarity
        );

        isRolling = false;
        rollCoroutine = null;

        if (rerollButton != null)
            rerollButton.interactable = true;
    }

    // =====================================
    // VISTA ALEATORIA DEL GACHA
    // =====================================

    private void ShowRandomClassPreview()
    {
        List<PlayerArchetype> validClasses =
            new List<PlayerArchetype>();

        foreach (PlayerArchetype archetype in availableClasses)
        {
            if (archetype != null)
                validClasses.Add(archetype);
        }

        if (validClasses.Count == 0)
            return;

        int randomIndex = UnityEngine.Random.Range(
            0, validClasses.Count
        );

        PlayerArchetype previewClass =
            validClasses[randomIndex];

        if (classNameText != null)
        {
            classNameText.text = previewClass.archetypeName;
            classNameText.color = previewClass.classNameColor;
        }
    }

    // =====================================
    // OBTENER CLASES DE UNA RAREZA
    // =====================================

    private List<PlayerArchetype> GetClassesByRarity(
        PlayerClassRarity rarity)
    {
        List<PlayerArchetype> result =
            new List<PlayerArchetype>();

        foreach (PlayerArchetype archetype in availableClasses)
        {
            if (archetype == null)
                continue;

            if (archetype.rarity == rarity)
                result.Add(archetype);
        }

        return result;
    }

    // =====================================
    // ACTUALIZAR TEXTO DE CLASE
    // =====================================

    private void UpdateClassDisplay()
    {
        if (classNameText == null)
            return;

        if (selectedClass == null)
        {
            classNameText.text = "Sin clase";
            classNameText.color = Color.white;
            return;
        }

        classNameText.text = selectedClass.archetypeName;
        classNameText.color = selectedClass.classNameColor;
    }

    // =====================================
    // CLASE INICIAL
    // =====================================

    public void SetDefaultClass()
    {
        selectedClass = defaultClass;

        UpdateClassDisplay();

        if (defaultClass == null)
        {
            Debug.LogError(
                "No se ha asignado la clase inicial del jugador."
            );
            return;
        }

        Debug.Log(
            "CLASE INICIAL: " + defaultClass.archetypeName
        );
    }

    // =====================================
    // GUARDAR CLASE SELECCIONADA
    // =====================================

    public void SaveSelectedClass()
    {
        if (isRolling)
        {
            Debug.LogWarning(
                "Espera a que termine el sorteo antes de guardar."
            );
            return;
        }

        if (selectedClass == null)
        {
            Debug.LogWarning("No hay ninguna clase seleccionada.");
            return;
        }

        PlayerPrefs.SetString(
            CLASS_KEY,
            selectedClass.archetypeId
        );

        PlayerPrefs.Save();

        Debug.Log(
            "CLASE GUARDADA: " + selectedClass.archetypeName
        );
    }

    // =====================================
    // CARGAR CLASE GUARDADA O INICIAL
    // =====================================

    public void LoadSavedOrDefault()
    {
        string savedId = PlayerPrefs.GetString(CLASS_KEY, "");

        if (!string.IsNullOrEmpty(savedId))
        {
            foreach (PlayerArchetype archetype in availableClasses)
            {
                if (archetype == null)
                    continue;

                if (archetype.archetypeId == savedId)
                {
                    selectedClass = archetype;
                    UpdateClassDisplay();
                    return;
                }
            }
        }

        SetDefaultClass();
    }

    // =====================================
    // OBTENER TODAS LAS CLASES DISPONIBLES
    // =====================================

    public List<PlayerArchetype> GetAvailableClasses()
    {
        return new List<PlayerArchetype>(availableClasses);
    }

    // =====================================
    // EQUIPAR UNA CLASE DESBLOQUEADA
    // =====================================

    public bool EquipClass(PlayerArchetype archetype)
    {
        if (isRolling)
        {
            Debug.LogWarning(
                "No puedes equipar una clase durante el Gacha."
            );
            return false;
        }

        if (archetype == null)
            return false;

        if (!availableClasses.Contains(archetype))
        {
            Debug.LogWarning(
                "Esta clase no pertenece a las clases disponibles."
            );
            return false;
        }

        if (!PlayerClassOwnership.IsOwned(archetype))
        {
            Debug.LogWarning(
                "No puedes equipar una clase que no has desbloqueado."
            );
            return false;
        }

        selectedClass = archetype;

        UpdateClassDisplay();

        // Guardar inmediatamente la clase equipada.
        SaveSelectedClass();

        Debug.Log(
            "CLASE EQUIPADA: " + archetype.archetypeName
        );

        return true;
    }

    // =====================================
    // OBTENER CLASE ACTUAL
    // =====================================

    public PlayerArchetype GetSelectedClass()
    {
        return selectedClass;
    }
}
