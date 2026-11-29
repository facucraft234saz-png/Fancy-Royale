
using UnityEngine;

public class SurvivorPlayer : MonoBehaviour
{
    [Header("Identity")]
    public string characterName;
    public string gender;

    [Header("Appearance")]
    [SerializeField] private SpriteRenderer bodyRenderer;

    [Header("Gender Colors")]
    [SerializeField]
    private Color maleColor =
        new Color(0.30f, 0.42f, 0.36f);

    [SerializeField]
    private Color femaleColor =
        new Color(0.48f, 0.35f, 0.40f);

    private void Start()
    {
        LoadSavedCharacter();
    }

    // =====================================
    // CARGAR SUPERVIVIENTE
    // =====================================

    public void LoadSavedCharacter()
    {
        characterName = PlayerPrefs.GetString(
            "Player_Name", "Superviviente");

        gender = PlayerPrefs.GetString(
            "Player_Gender", "Masculino");

        // Utilizar el nombre guardado.
        gameObject.name = characterName;

        // Aplicar apariencia provisional.
        if (bodyRenderer != null)
        {
            bodyRenderer.color =
                gender == "Masculino"
                ? maleColor
                : femaleColor;
        }

        Debug.Log(
            "SUPERVIVIENTE CARGADO: " +
            characterName + " - " + gender
        );
    }
}
