
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CharacterCustomizer : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Button maleButton;
    [SerializeField] private Button femaleButton;

    [Header("Character Preview")]
    [SerializeField] private SpriteRenderer bodyRenderer;

    [Header("Gender Colors")]
    [SerializeField]
    private Color maleColor =
        new Color(0.30f, 0.42f, 0.36f);

    [SerializeField]
    private Color femaleColor =
        new Color(0.48f, 0.35f, 0.40f);

    [Header("CLASS SELECTION")]
    [SerializeField] private PlayerClassGacha classGacha;

    private string characterName = "Superviviente";
    private string gender = "Masculino";

    private const string NAME_KEY = "Player_Name";
    private const string GENDER_KEY = "Player_Gender";
    private const string CREATED_KEY = "Player_Created";

    public bool HasSavedCharacter
    {
        get { return PlayerPrefs.GetInt(CREATED_KEY, 0) == 1; }
    }

    private void Start()
    {
        if (maleButton != null)
            maleButton.onClick.AddListener(SelectMale);

        if (femaleButton != null)
            femaleButton.onClick.AddListener(SelectFemale);

        LoadSavedCharacter();
    }

    private void OnDestroy()
    {
        if (maleButton != null)
            maleButton.onClick.RemoveListener(SelectMale);

        if (femaleButton != null)
            femaleButton.onClick.RemoveListener(SelectFemale);
    }

    // =====================================
    // GÉNERO
    // =====================================

    public void SelectMale()
    {
        gender = "Masculino";
        UpdateCharacterPreview();
    }

    public void SelectFemale()
    {
        gender = "Femenino";
        UpdateCharacterPreview();
    }

    // =====================================
    // VISTA DEL PERSONAJE
    // =====================================

    private void UpdateCharacterPreview()
    {
        if (bodyRenderer == null)
            return;

        bodyRenderer.color =
            gender == "Masculino" ? maleColor : femaleColor;
    }

    // =====================================
    // GUARDAR PERSONAJE Y CLASE
    // =====================================

    public void SaveCharacter()
    {
        // Impedir guardar durante la ruleta.
        if (classGacha != null && classGacha.IsRolling)
        {
            Debug.LogWarning(
                "Espera a que termine el Gacha antes de guardar."
            );
            return;
        }

        if (classGacha == null)
        {
            Debug.LogError(
                "Falta asignar PlayerClassGacha."
            );
            return;
        }

        if (classGacha.SelectedClass == null)
        {
            Debug.LogWarning(
                "No hay ninguna clase seleccionada."
            );
            return;
        }

        if (nameInput != null)
            characterName = nameInput.text.Trim();

        if (string.IsNullOrWhiteSpace(characterName))
            characterName = "Superviviente";

        PlayerPrefs.SetString(NAME_KEY, characterName);
        PlayerPrefs.SetString(GENDER_KEY, gender);
        PlayerPrefs.SetInt(CREATED_KEY, 1);

        classGacha.SaveSelectedClass();

        PlayerPrefs.Save();

        Debug.Log(
            "PERSONAJE GUARDADO: " +
            characterName + " - " + gender +
            " | CLASE: " +
            classGacha.SelectedClass.archetypeName
        );
    }

    // =====================================
    // DESCARTAR CAMBIOS
    // =====================================

    public void DiscardChanges()
    {
        if (classGacha != null && classGacha.IsRolling)
        {
            Debug.LogWarning(
                "Espera a que termine el Gacha antes de descartar."
            );
            return;
        }

        LoadSavedCharacter();

        Debug.Log("CAMBIOS DESCARTADOS.");
    }

    // =====================================
    // CARGAR PERSONAJE Y CLASE
    // =====================================

    public void LoadSavedCharacter()
    {
        characterName = PlayerPrefs.GetString(
            NAME_KEY, "Superviviente");

        gender = PlayerPrefs.GetString(
            GENDER_KEY, "Masculino");

        if (nameInput != null)
            nameInput.text = characterName;

        if (classGacha != null)
            classGacha.LoadSavedOrDefault();

        UpdateCharacterPreview();
    }
}
