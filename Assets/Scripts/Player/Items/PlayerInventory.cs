
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("PLAYER REFERENCES")]
    [SerializeField] private PlayerStats playerStats;

    [Header("STARTING ITEMS")]
    [SerializeField]
    private List<PlayerItem> startingItems = new List<PlayerItem>();

    [Header("CURRENT INVENTORY")]
    [SerializeField]
    private List<PlayerItem> items = new List<PlayerItem>();

    [Header("ITEM EQUIPMENT STATES")]
    [Tooltip("True = equipado. False = desequipado.")]
    [SerializeField]
    private List<bool> equippedStates = new List<bool>();

    public IReadOnlyList<PlayerItem> Items => items;

    public event Action OnInventoryChanged;

    private void Awake()
    {
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (playerStats == null)
        {
            Debug.LogError(
                "PLAYER INVENTORY: No se encontro PlayerStats."
            );

            enabled = false;
        }
    }

    private void Start()
    {
        if (playerStats == null)
            return;

        items.Clear();
        equippedStates.Clear();

        foreach (PlayerItem item in startingItems)
            AddItem(item);

        playerStats.FillVitalsToMaximum();

        Debug.Log(
            "INVENTARIO INICIAL CARGADO. ITEMS: " + items.Count
        );
    }

    // =====================================
    // AGREGAR ITEM
    // =====================================

    public bool AddItem(PlayerItem item)
    {
        if (item == null || playerStats == null)
            return false;

        int currentCount = GetItemCount(item);

        // Los items básicos respetan su máximo de stack.
        if (item.ItemType == PlayerItemType.Basico)
        {
            if (currentCount >= item.MaxStackCount)
            {
                Debug.LogWarning(
                    "MAXIMO ALCANZADO: " + item.ItemName +
                    " (" + currentCount + "/" +
                    item.MaxStackCount + ")"
                );

                return false;
            }
        }

        items.Add(item);
        equippedStates.Add(true);

        // Cada copia aplica sus propias mejoras.
        playerStats.EquipItem(item);

        OnInventoryChanged?.Invoke();

        Debug.Log(
            "ITEM AGREGADO: " + item.ItemName +
            " | STACK: " + (currentCount + 1) +
            "/" + item.MaxStackCount
        );

        return true;
    }

    // =====================================
    // ELIMINAR UNA COPIA DEL ITEM
    // =====================================

    public void RemoveItem(PlayerItem item)
    {
        if (item == null || playerStats == null)
            return;

        int index = items.IndexOf(item);

        if (index < 0)
            return;

        if (equippedStates[index])
            playerStats.UnequipItem(item);

        items.RemoveAt(index);
        equippedStates.RemoveAt(index);

        OnInventoryChanged?.Invoke();

        Debug.Log(
            "ITEM ELIMINADO: " + item.ItemName
        );
    }

    // =====================================
    // CONSULTAR CANTIDAD
    // =====================================

    public bool HasItem(PlayerItem item)
    {
        return item != null && items.Contains(item);
    }

    public int GetItemCount(PlayerItem item)
    {
        if (item == null)
            return 0;

        int count = 0;

        foreach (PlayerItem storedItem in items)
        {
            if (storedItem == item)
                count++;
        }

        return count;
    }

    public int GetEquippedItemCount(PlayerItem item)
    {
        if (item == null)
            return 0;

        int count = 0;

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] == item &&
                i < equippedStates.Count &&
                equippedStates[i])
            {
                count++;
            }
        }

        return count;
    }

    // =====================================
    // CONSULTAR EQUIPAMIENTO
    // =====================================

    public bool IsItemEquippedAt(int index)
    {
        if (index < 0 || index >= equippedStates.Count)
            return false;

        return equippedStates[index];
    }

    // Devuelve true si todas las copias están equipadas.
    public bool AreAllCopiesEquipped(PlayerItem item)
    {
        int total = GetItemCount(item);

        if (total <= 0)
            return false;

        return GetEquippedItemCount(item) == total;
    }

    // =====================================
    // EQUIPAR / DESEQUIPAR TODAS LAS COPIAS
    // =====================================

    public void SetBasicItemEquipped(
        PlayerItem item,
        bool equipped
    )
    {
        if (playerStats == null || item == null)
            return;

        if (item.ItemType != PlayerItemType.Basico)
            return;

        bool changed = false;

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] != item)
                continue;

            if (equippedStates[i] == equipped)
                continue;

            if (equipped)
                playerStats.EquipItem(item);
            else
                playerStats.UnequipItem(item);

            equippedStates[i] = equipped;
            changed = true;
        }

        if (changed)
        {
            Debug.Log(
                (equipped ? "ITEMS EQUIPADOS: " : "ITEMS DESEQUIPADOS: ") +
                item.ItemName +
                " | CANTIDAD: " + GetItemCount(item)
            );

            OnInventoryChanged?.Invoke();
        }
    }
}
