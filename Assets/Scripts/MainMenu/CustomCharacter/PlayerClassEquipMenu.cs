
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerClassEquipMenu : MonoBehaviour
{
    [Header("REFERENCES")]
    [SerializeField] private PlayerClassGacha classGacha;
    [SerializeField] private PlayerClassInfoPanel infoPanel;

    [Header("OPEN MENU")]
    [SerializeField] private Button openMenuButton;
    [SerializeField] private GameObject menuPanel;

    [Header("CLASS LIST")]
    [SerializeField] private Transform listContent;
    [SerializeField] private Button classButtonPrefab;

    [Header("RIGHT SIDE BUTTONS")]
    [SerializeField] private Button equipClassButton;
    [SerializeField] private Button infoButton;
    [SerializeField] private Button cancelButton;

    [Header("BUTTON COLORS")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField]
    private Color selectedColor =
        new Color(0.65f, 0.85f, 1f);

    private PlayerArchetype selectedArchetype;

    private readonly List<Button> generatedButtons =
        new List<Button>();

    private void Awake()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);
    }

    private void Start()
    {
        if (openMenuButton != null)
            openMenuButton.onClick.AddListener(OpenMenu);

        if (equipClassButton != null)
            equipClassButton.onClick.AddListener(EquipSelectedClass);

        if (infoButton != null)
            infoButton.onClick.AddListener(ShowSelectedClassInfo);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(CloseMenu);

        UpdateActionButtons();
    }

    private void OnDestroy()
    {
        if (openMenuButton != null)
            openMenuButton.onClick.RemoveListener(OpenMenu);

        if (equipClassButton != null)
            equipClassButton.onClick.RemoveListener(EquipSelectedClass);

        if (infoButton != null)
            infoButton.onClick.RemoveListener(ShowSelectedClassInfo);

        if (cancelButton != null)
            cancelButton.onClick.RemoveListener(CloseMenu);
    }

    // =====================================
    // ABRIR MENÚ
    // =====================================

    public void OpenMenu()
    {
        if (classGacha == null)
        {
            Debug.LogError("PlayerClassGacha no está asignado.");
            return;
        }

        if (classGacha.IsRolling)
        {
            Debug.LogWarning(
                "No puedes abrir el menú mientras se ejecuta el Gacha."
            );
            return;
        }

        if (menuPanel != null)
            menuPanel.SetActive(true);

        GenerateClassList();
    }

    // =====================================
    // GENERAR LISTA DE CLASES DESBLOQUEADAS
    // =====================================

    private void GenerateClassList()
    {
        ClearClassList();

        selectedArchetype = null;

        List<PlayerArchetype> availableClasses =
            classGacha.GetAvailableClasses();

        foreach (PlayerArchetype archetype in availableClasses)
        {
            if (archetype == null)
                continue;

            // Mostrar solamente clases desbloqueadas.
            if (!PlayerClassOwnership.IsOwned(archetype))
                continue;

            CreateClassButton(archetype);
        }

        // Seleccionar automáticamente la clase equipada,
        // si está presente en la lista.
        foreach (PlayerArchetype archetype in availableClasses)
        {
            if (archetype == null)
                continue;

            if (archetype == classGacha.SelectedClass &&
                PlayerClassOwnership.IsOwned(archetype))
            {
                SelectClass(archetype);
                break;
            }
        }

        // Si no se encontró la clase actual, seleccionar la primera.
        if (selectedArchetype == null)
        {
            foreach (PlayerArchetype archetype in availableClasses)
            {
                if (archetype != null &&
                    PlayerClassOwnership.IsOwned(archetype))
                {
                    SelectClass(archetype);
                    break;
                }
            }
        }

        UpdateActionButtons();
    }

    // =====================================
    // CREAR BOTÓN DE UNA CLASE
    // =====================================

    private void CreateClassButton(PlayerArchetype archetype)
    {
        if (listContent == null || classButtonPrefab == null)
        {
            Debug.LogError(
                "Falta asignar List Content o Class Button Prefab."
            );
            return;
        }

        Button newButton = Instantiate(
            classButtonPrefab,
            listContent
        );

        TMP_Text buttonText =
            newButton.GetComponentInChildren<TMP_Text>();

        if (buttonText != null)
        {
            buttonText.text = archetype.archetypeName;
            buttonText.color = archetype.classNameColor;
        }

        newButton.onClick.AddListener(
            () => SelectClass(archetype)
        );

        generatedButtons.Add(newButton);
    }

    // =====================================
    // SELECCIONAR CLASE
    // =====================================

    private void SelectClass(PlayerArchetype archetype)
    {
        if (archetype == null)
            return;

        selectedArchetype = archetype;

        UpdateListSelection();
        UpdateActionButtons();
    }

    // =====================================
    // ACTUALIZAR ASPECTO DE LA LISTA
    // =====================================

    private void UpdateListSelection()
    {
        foreach (Button button in generatedButtons)
        {
            if (button == null)
                continue;

            TMP_Text buttonText =
                button.GetComponentInChildren<TMP_Text>();

            if (buttonText == null)
                continue;

            // Comparar el nombre del botón con la clase seleccionada.
            bool isSelected =
                buttonText.text == selectedArchetype.archetypeName;

            buttonText.color = isSelected
                ? selectedColor
                : normalColor;
        }
    }

    // =====================================
    // EQUIPAR CLASE SELECCIONADA
    // =====================================

    private void EquipSelectedClass()
    {
        if (selectedArchetype == null)
            return;

        bool equipped =
            classGacha.EquipClass(selectedArchetype);

        if (equipped)
        {
            Debug.Log(
                "AHORA ESTÁS EQUIPANDO: " +
                selectedArchetype.archetypeName
            );

            CloseMenu();
        }
    }

    // =====================================
    // ABRIR INFORMACIÓN DE LA CLASE SELECCIONADA
    // =====================================

    private void ShowSelectedClassInfo()
    {
        if (selectedArchetype == null)
            return;

        if (infoPanel == null)
        {
            Debug.LogError(
                "PlayerClassInfoPanel no está asignado."
            );
            return;
        }

        infoPanel.ShowClassInfoFor(selectedArchetype);
    }

    // =====================================
    // ACTUALIZAR ESTADO DE LOS BOTONES
    // =====================================

    private void UpdateActionButtons()
    {
        bool hasSelection = selectedArchetype != null;

        if (equipClassButton != null)
            equipClassButton.interactable = hasSelection;

        if (infoButton != null)
            infoButton.interactable = hasSelection;
    }

    // =====================================
    // LIMPIAR LISTA
    // =====================================

    private void ClearClassList()
    {
        generatedButtons.Clear();

        if (listContent == null)
            return;

        for (int i = listContent.childCount - 1; i >= 0; i--)
        {
            Destroy(listContent.GetChild(i).gameObject);
        }
    }

    // =====================================
    // CERRAR MENÚ
    // =====================================

    public void CloseMenu()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);
    }
}
