
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("PLAYER REFERENCES")]
    [SerializeField] private PlayerStats playerStats;

    [Header("STARTING ITEMS")]
    [Tooltip("Items que el jugador recibira al comenzar Gameplay.")]
    [SerializeField]
    private List<PlayerItem> startingItems =
        new List<PlayerItem>();

    [Header("CURRENT INVENTORY")]
    [Tooltip("Items que posee actualmente el jugador.")]
    [SerializeField]
    private List<PlayerItem> items =
        new List<PlayerItem>();

    public IReadOnlyList<PlayerItem> Items => items;

    private void Awake()
    {
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (playerStats == null)
        {
            Debug.LogError(
                "PLAYER INVENTORY: No se encontro PlayerStats " +
                "en el objeto Player."
            );

            enabled = false;
        }
    }

    private void Start()
    {
        if (playerStats == null)
            return;

        items.Clear();

        // Cargar los items configurados en el Inspector.
        foreach (PlayerItem item in startingItems)
        {
            AddItem(item);
        }

        // Comenzar con las vitales llenas,
        // incluyendo los aumentos de las armaduras.
        playerStats.FillVitalsToMaximum();

        Debug.Log(
            "INVENTARIO INICIAL CARGADO. ITEMS: " + items.Count
        );
    }

    // =====================================
    // AGREGAR ITEM
    // =====================================

    public void AddItem(PlayerItem item)
    {
        if (item == null)
        {
            Debug.LogWarning(
                "No se puede agregar un item nulo."
            );

            return;
        }

        if (playerStats == null)
            return;

        items.Add(item);

        // Aplicar directamente los atributos del item.
        playerStats.EquipItem(item);

        Debug.Log(
            "ITEM AGREGADO AL INVENTARIO: " + item.ItemName
        );
    }

    // =====================================
    // ELIMINAR ITEM
    // =====================================

    public void RemoveItem(PlayerItem item)
    {
        if (item == null || playerStats == null)
            return;

        // Elimina una sola copia del item.
        if (!items.Remove(item))
            return;

        playerStats.UnequipItem(item);

        Debug.Log(
            "ITEM ELIMINADO DEL INVENTARIO: " + item.ItemName
        );
    }

    // =====================================
    // CONSULTAR INVENTARIO
    // =====================================

    public bool HasItem(PlayerItem item)
    {
        return item != null && items.Contains(item);
    }

    public int GetItemCount(PlayerItem item)
    {
        if (item == null)
            return 0;

        return items.FindAll(
            storedItem => storedItem == item
        ).Count;
    }
}
