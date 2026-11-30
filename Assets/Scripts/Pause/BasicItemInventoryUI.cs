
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
    [SerializeField] private TMP_Text itemDescription;
    [SerializeField] private Image selectedItemIcon;

    [Header("MENSAJES")]
    [SerializeField]
    private string emptyInventoryMessage =
        "No tienes items basicos.";

    private readonly List<GameObject> createdButtons =
        new List<GameObject>();

    private void OnEnable()
    {
        RefreshInventory();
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

        // Ocultar información anterior.
        ClearSelectedItem();

        IReadOnlyList<PlayerItem> items =
            playerInventory.Items;

        int basicItemsFound = 0;

        foreach (PlayerItem item in items)
        {
            if (item == null)
                continue;

            if (item.ItemType != PlayerItemType.Basico)
                continue;

            CreateItemButton(item);
            basicItemsFound++;
        }

        if (basicItemsFound == 0 && itemDescription != null)
        {
            itemDescription.text = emptyInventoryMessage;
        }

        Debug.Log(
            "INVENTARIO VISUAL ACTUALIZADO. ITEMS BASICOS: " +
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

        Button button = buttonObject.GetComponent<Button>();

        if (button == null)
        {
            Debug.LogError(
                "ITEM BUTTON PREFAB: No tiene componente Button."
            );

            return;
        }

        // Buscar la imagen del icono dentro del prefab.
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
        else
        {
            Debug.LogWarning(
                "ITEM BUTTON PREFAB: No se encontró una imagen " +
                "hija para el icono."
            );
        }

        // Color del botón según el item.
        Image backgroundImage =
            buttonObject.GetComponent<Image>();

        if (backgroundImage != null)
            backgroundImage.color = item.ItemColor;

        // Capturar el item correspondiente a este botón.
        PlayerItem selectedItem = item;

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(
            () => ShowItemInformation(selectedItem)
        );
    }

    // =====================================
    // MOSTRAR INFORMACION DEL ITEM
    // =====================================

    private void ShowItemInformation(PlayerItem item)
    {
        if (item == null)
            return;

        if (itemDescription != null)
            itemDescription.text = item.Description;

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = item.Icon;
            selectedItemIcon.enabled = item.Icon != null;
            selectedItemIcon.preserveAspect = true;
        }

        Debug.Log(
            "ITEM SELECCIONADO: " + item.ItemName
        );
    }

    // =====================================
    // LIMPIAR INFORMACION
    // =====================================

    private void ClearSelectedItem()
    {
        if (itemDescription != null)
            itemDescription.text = "";

        if (selectedItemIcon != null)
        {
            selectedItemIcon.sprite = null;
            selectedItemIcon.enabled = false;
        }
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
