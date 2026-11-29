
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject customizationPanel;

    [Header("Character")]
    [SerializeField] private GameObject characterPreview;
    [SerializeField] private CharacterCustomizer characterCustomizer;

    [Header("Game Settings")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    private void Start()
    {
        ShowMainMenu();
    }

    // =====================================
    // ABRIR PERSONALIZACIÓN
    // =====================================

    public void OpenMenuCustomization()
    {
        mainMenuPanel.SetActive(false);
        customizationPanel.SetActive(true);

        if (characterPreview != null)
            characterPreview.SetActive(true);

        if (characterCustomizer != null)
            characterCustomizer.LoadSavedCharacter();

        Debug.Log("MENÚ DE PERSONALIZACIÓN ABIERTO.");
    }

    // =====================================
    // CERRAR PERSONALIZACIÓN
    // =====================================

    public void CloseMenuCustomization()
    {
        if (characterCustomizer != null)
            characterCustomizer.DiscardChanges();

        customizationPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        if (characterPreview != null)
            characterPreview.SetActive(false);

        Debug.Log("MENÚ DE PERSONALIZACIÓN CERRADO.");
    }

    // =====================================
    // MOSTRAR MENÚ PRINCIPAL
    // =====================================

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        customizationPanel.SetActive(false);

        if (characterPreview != null)
            characterPreview.SetActive(false);
    }

    // =====================================
    // INICIAR PARTIDA
    // =====================================

    public void PlayGame()
    {
        if (characterCustomizer == null)
        {
            Debug.LogError(
                "No se ha asignado CharacterCustomizer en MenuManager.");
            return;
        }

        if (!characterCustomizer.HasSavedCharacter)
        {
            Debug.LogWarning(
                "Primero debes personalizar y guardar tu superviviente.");
            return;
        }

        Debug.Log("INICIANDO PARTIDA...");

        SceneManager.LoadScene(gameplaySceneName);
    }
}
