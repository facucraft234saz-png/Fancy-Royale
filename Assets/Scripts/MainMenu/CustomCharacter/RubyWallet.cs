
using UnityEngine;
using System;

public class RubyWallet : MonoBehaviour
{
    public static RubyWallet Instance { get; private set; }

    [Header("INITIAL SETTINGS")]
    [SerializeField] private int startingRubies = 50;

    [Header("DEBUG")]
    [SerializeField] private int currentRubies;

    private const string RUBIES_KEY = "Player_Rubies";

    public int CurrentRubies => currentRubies;

    public event Action<int> OnRubiesChanged;

    private void Awake()
    {
        // Evitar duplicados al cambiar de escena.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadRubies();
    }

    // =====================================
    // CARGAR RUBIES
    // =====================================

    private void LoadRubies()
    {
        if (PlayerPrefs.HasKey(RUBIES_KEY))
        {
            currentRubies = PlayerPrefs.GetInt(
                RUBIES_KEY
            );
        }
        else
        {
            currentRubies = startingRubies;
            SaveRubies();
        }

        OnRubiesChanged?.Invoke(currentRubies);

        Debug.Log("RUBIES CARGADOS: " + currentRubies);
    }

    // =====================================
    // GUARDAR RUBIES
    // =====================================

    private void SaveRubies()
    {
        PlayerPrefs.SetInt(
            RUBIES_KEY,
            currentRubies
        );

        PlayerPrefs.Save();
    }

    // =====================================
    // AÑADIR RUBIES
    // =====================================

    public void AddRubies(int amount)
    {
        if (amount <= 0)
            return;

        currentRubies += amount;

        SaveRubies();

        OnRubiesChanged?.Invoke(currentRubies);

        Debug.Log("RUBIES RECIBIDOS: +" + amount +
                  " | TOTAL: " + currentRubies);
    }

    // =====================================
    // GASTAR RUBIES
    // =====================================

    public bool SpendRubies(int amount)
    {
        if (amount <= 0)
            return false;

        if (currentRubies < amount)
        {
            Debug.LogWarning("NO TIENES SUFICIENTES RUBIES.");
            return false;
        }

        currentRubies -= amount;

        SaveRubies();

        OnRubiesChanged?.Invoke(currentRubies);

        Debug.Log("RUBIES GASTADOS: -" + amount +
                  " | TOTAL: " + currentRubies);

        return true;
    }

    // =====================================
    // CONSULTAR RUBIES
    // =====================================

    public bool HasEnoughRubies(int amount)
    {
        return currentRubies >= amount;
    }
}
