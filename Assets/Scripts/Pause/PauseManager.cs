
using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("REFERENCIAS")]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private PlayerController2D player;
    [SerializeField] private BasicItemInventoryUI inventoryUI;

    [Header("ESTADO")]
    [SerializeField] private bool isPaused;

    public bool IsPaused => isPaused;

    private void Start()
    {
        Time.timeScale = 1f;
        isPaused = false;

        if (pauseMenu != null)
            pauseMenu.SetActive(false);
        else
            Debug.LogError("PAUSE MANAGER: No se asignó Pause Menu.");

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
        else
            Debug.LogError("PAUSE MANAGER: No se asignó Inventory Panel.");
    }

    // =====================================
    // ACTIVAR PAUSA
    // =====================================

    public void PauseGame()
    {
        if (isPaused)
            return;

        isPaused = true;

        if (player != null)
            player.StopHorizontalMovement();

        Time.timeScale = 0f;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(true);

        Debug.Log("JUEGO PAUSADO.");
    }

    // =====================================
    // ABRIR INVENTARIO
    // =====================================

    public void OpenInventory()
    {
        if (!isPaused)
            return;

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        if (inventoryPanel != null)
            inventoryPanel.SetActive(true);

        if (inventoryUI != null)
            inventoryUI.RefreshInventory();

        Debug.Log("INVENTARIO ABIERTO.");
    }

    // =====================================
    // CERRAR INVENTARIO
    // =====================================

    public void CloseInventory()
    {
        if (!isPaused)
            return;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        if (pauseMenu != null)
            pauseMenu.SetActive(true);

        Debug.Log("INVENTARIO CERRADO.");
    }

    // =====================================
    // REANUDAR PARTIDA
    // =====================================

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        Debug.Log("JUEGO REANUDADO.");
    }

    // =====================================
    // SEGURIDAD AL DESTRUIR EL OBJETO
    // =====================================

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
