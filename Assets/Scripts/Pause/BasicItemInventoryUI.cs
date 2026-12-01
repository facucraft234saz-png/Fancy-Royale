
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BasicItemInventoryUI : MonoBehaviour
{
    [Header("REFERENCIAS DEL INVENTARIO")]
    [SerializeField] private PlayerInventory playerInventory;

    [Header("LISTA DE ITEMS")]
    [SerializeField] private Transform content;
    [SerializeField] private GameObject itemButtonPrefab;

    [Header("INFORMACION DEL ITEM")]
    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text itemDescription;
    [SerializeField] private Image selectedItemIcon;
    [SerializeField] private TMP_Text stackText;

    [Header("EQUIPAMIENTO")]
    [SerializeField] private Button basicItemEquipButton;
    [SerializeField] private TMP_Text equipButtonText;

    [Header("COLORES DEL BOTON")]
    [SerializeField] private Color equipColor = Color.green;
    [SerializeField] private Color unequipColor = Color.red;

    [Header("MENSAJES")]
    [SerializeField]
    private string emptyInventoryMessage = "No tienes items basicos.";

    private readonly List<GameObject> createdButtons =
        new List<GameObject>();

    private PlayerItem selectedItem;

    private void OnEnable()
    {
        if (playerInventory != null)
            playerInventory.OnInventoryChanged += RefreshInventory;

        RefreshInventory();
    }

    private void OnDisable()
    {
        if (playerInventory != null)
            playerInventory.OnInventoryChanged -= RefreshInventory;
    }

    // =====================================
    // ACTUALIZAR INVENTARIO
    // =====================================

    public void RefreshInventory()
    {
        ClearButtons();

        if (playerInventory == null ||
            content == null ||
            itemButtonPrefab == null)
        {
            Debug.LogError(
                "BASIC ITEM INVENTORY: Faltan referencias."
            );

            return;
        }

        IReadOnlyList<PlayerItem> items =
            playerInventory.Items;

        HashSet<PlayerItem> alreadyDisplayed =
            new HashSet<PlayerItem>();

        int basicItemsFound = 0;

        for (int i = 0; i < items.Count; i++)
        {
            PlayerItem item = items[i];

            if (item == null ||
                item.ItemType != PlayerItemType.Basico)
                continue;

            // Mostrar un solo icono por tipo de item stackeable.
            if (item.IsStackable)
            {
                if (!alreadyDisplayed.Add(item))
                    continue;
            }

            CreateItemButton(item);
            basicItemsFound++;
        }

        if (basicItemsFound == 0)
        {
            ClearSelectedItem();

            if (itemDescription != null)
                itemDescription.text = emptyInventoryMessage;

            return;
        }

        // Conservar el item seleccionado.
        if (selectedItem != null &&
            playerInventory.HasItem(selectedItem))
        {
            ShowItemInformation(selectedItem);
        }
        else
        {
            ClearSelectedItem();
        }

        Debug.Log(
            "INVENTARIO VISUAL ACTUALIZADO. ICONOS: " +
            basicItemsFound
        );
    }

    // =====================================
    // CREAR BOTON DEL ITEM
    // =====================================

    private void CreateItemButton(PlayerItem item)
    {
        GameObject buttonObject = Instantiate(
            itemButtonPrefab,
            content
        );

        createdButtons.Add(buttonObject);

        Button button =
            buttonObject.GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError(
                "ITEM BUTTON PREFAB: No tiene componente Button."
            );

            return;
        }

        // Buscar el icono.
        Image[] images =
            buttonObject.GetComponentsInChildren<Image>(true);

        Image iconImage = null;

        foreach (Image image in images)
        {
            if (image.gameObject != buttonObject)
            {
                iconImage = image;
                break;
            }
        }

        if (iconImage != null)
        {
            iconImage.sprite = item.Icon;
            iconImage.enabled = item.Icon != null;
            iconImage.preserveAspect = true;
        }

        // Color del fondo.
        Image backgroundImage =
            buttonObject.GetComponent<Image>();

        if (backgroundImage != null)
            backgroundImage.color = item.ItemColor;

        // Actualizar contador del stack.
        UpdateButtonStackText(buttonObject, item);

        // Mostrar X si está desequipado.
        UpdateButtonEquipmentMark(buttonObject, item);

        // Seleccionar item.
        PlayerItem capturedItem = item;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            () => ShowItemInformation(capturedItem)
        );
    }

    // =====================================
    // CONTADOR DEL STACK
    // =====================================

    private void UpdateButtonStackText(
        GameObject buttonObject,
        PlayerItem item
    )
    {
        Transform stackTransform =
            buttonObject.transform.Find("StackCountText");

        if (stackTransform == null)
        {
            if (item.IsStackable)
            {
                Debug.LogWarning(
                    "Falta StackCountText en el prefab."
                );
            }

            return;
        }

        TMP_Text countText =
            stackTransform.GetComponent<TMP_Text>();

        if (countText == null)
            return;

        bool showCount = item.IsStackable;

        countText.gameObject.SetActive(showCount);

        if (showCount)
        {
            int count =
                playerInventory.GetItemCount(item);

            countText.text = count.ToString();
        }
    }

    // =====================================
    // MARCA X DE DESEQUIPADO
    // =====================================

    private void UpdateButtonEquipmentMark(
        GameObject buttonObject,
        PlayerItem item
    )
    {
        Transform markTransform =
            buttonObject.transform.Find("UnequippedX");

        if (markTransform == null)
        {
            Debug.LogWarning(
                "Falta UnequippedX en el prefab BasicItemButton."
            );

            return;
        }

        // Para los stackeables se comprueba si
        // todas sus copias están equipadas.
        bool allEquipped =
            playerInventory.AreAllCopiesEquipped(item);

        bool showX = !allEquipped;

        markTransform.gameObject.SetActive(showX);

        TMP_Text markText =
            markTransform.GetComponent<TMP_Text>();

        if (markText != null)
        {
            markText.text = "X";
            markText.color = Color.red;
        }
    }

    // =====================================
    // MOSTRAR INFORMACION
    // =====================================

    private void ShowItemInformation(PlayerItem item)
    {
        if (item == null || playerInventory == null)
            return;

        selectedItem = item;

        if (itemName != null)
            itemName.text = item.ItemName;

        if (itemDescription != null)
            itemDescription.text = item.Description;

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = item.Icon;
            selectedItemIcon.enabled = item.Icon != null;
            selectedItemIcon.preserveAspect = true;
        }

        UpdateStackText(item);

        if (basicItemEquipButton != null)
        {
            basicItemEquipButton.gameObject.SetActive(true);
        }

        UpdateEquipButton();
    }

    // =====================================
    // INFORMACION DEL STACK
    // =====================================

    private void UpdateStackText(PlayerItem item)
    {
        if (stackText == null || item == null)
            return;

        int currentCount =
            playerInventory.GetItemCount(item);

        int maxCount = item.MaxStackCount;

        stackText.text =
            "Stack: " + currentCount + "/" + maxCount;
    }

    // =====================================
    // ACTUALIZAR BOTON EQUIPAR
    // =====================================

    private void UpdateEquipButton()
    {
        if (selectedItem == null ||
            playerInventory == null)
            return;

        bool allEquipped =
            playerInventory.AreAllCopiesEquipped(selectedItem);

        // Todas equipadas = botón rojo DESEQUIPAR.
        // Alguna desequipada = botón verde EQUIPAR.
        bool canUnequip = allEquipped;

        if (equipButtonText != null)
        {
            equipButtonText.text =
                canUnequip ? "DESEQUIPAR" : "EQUIPAR";
        }

        if (basicItemEquipButton != null)
        {
            basicItemEquipButton.interactable = true;

            Color targetColor =
                canUnequip ? unequipColor : equipColor;

            // Configurar también Color Tint del Button.
            ColorBlock colors =
                basicItemEquipButton.colors;

            colors.normalColor = targetColor;
            colors.highlightedColor = targetColor;
            colors.pressedColor = targetColor;
            colors.selectedColor = targetColor;
            colors.disabledColor = targetColor;

            basicItemEquipButton.colors = colors;

            Image buttonImage =
                basicItemEquipButton.GetComponent<Image>();

            if (buttonImage != null)
                buttonImage.color = targetColor;
        }
    }

    // =====================================
    // EQUIPAR / DESEQUIPAR
    // =====================================

    public void ToggleSelectedItemEquipment()
    {
        if (selectedItem == null ||
            playerInventory == null)
            return;

        bool allEquipped =
            playerInventory.AreAllCopiesEquipped(selectedItem);

        // Si todas están equipadas, desequipar todas.
        // Si no, equipar todas.
        playerInventory.SetBasicItemEquipped(
            selectedItem,
            !allEquipped
        );

        // El inventario se actualiza mediante OnInventoryChanged.
    }

    // =====================================
    // LIMPIAR INFORMACION
    // =====================================

    private void ClearSelectedItem()
    {
        selectedItem = null;

        if (itemName != null)
            itemName.text = "";

        if (itemDescription != null)
            itemDescription.text = "";

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = null;
            selectedItemIcon.enabled = false;
        }

        if (stackText != null)
            stackText.text = "";

        if (basicItemEquipButton != null)
            basicItemEquipButton.gameObject.SetActive(false);
    }

    // =====================================
    // ELIMINAR BOTONES ANTERIORES
    // =====================================

    private void ClearButtons()
    {
        foreach (GameObject button in createdButtons)
        {
            if (button != null)
                Destroy(button);
        }

        createdButtons.Clear();
    }
}
