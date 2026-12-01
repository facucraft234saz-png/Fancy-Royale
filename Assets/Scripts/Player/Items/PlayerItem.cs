
using System.Collections.Generic;
using UnityEngine;

public enum PlayerItemType
{
    Basico,
    Armadura
}

public enum PlayerItemStat
{
    Velocidad,
    Aceleracion,
    Desaceleracion,
    Gravedad,
    FuerzaSalto,
    SaltosMaximos,
    VidaMaxima,
    EscudoMaximo
}

public enum PlayerItemValueType
{
    CantidadFija,
    Porcentaje
}

[System.Serializable]
public class PlayerItemUpgrade
{
    [Tooltip("Atributo que modificará esta mejora.")]
    public PlayerItemStat stat;

    [Tooltip("Cantidad fija o porcentaje.")]
    public PlayerItemValueType valueType;

    [Min(0f)]
    [Tooltip("Cantidad que se añadirá. Nunca puede ser negativa.")]
    public float amount;
}

[CreateAssetMenu(
    fileName = "NuevoItem",
    menuName = "Medieval Roguelike/Items/Item de Jugador"
)]
public class PlayerItem : ScriptableObject
{
    [Header("IDENTIDAD")]
    [SerializeField] private string itemName = "Nuevo Item";

    [TextArea(3, 5)]
    [SerializeField] private string description;

    [Header("ASPECTO")]
    [SerializeField] private Sprite icon;
    [SerializeField] private Color itemColor = Color.white;

    [Header("TIPO DE ITEM")]
    [SerializeField]
    private PlayerItemType itemType =
        PlayerItemType.Basico;

    [Header("STACK / ACUMULACION")]
    [Tooltip("Permite recolectar varias copias de este item.")]
    [SerializeField] private bool stackable = false;

    [Min(1)]
    [Tooltip("Cantidad máxima de copias que se pueden recolectar.")]
    [SerializeField] private int maxStackCount = 1;

    [Header("MEJORAS DEL ITEM")]
    [SerializeField]
    private List<PlayerItemUpgrade> upgrades =
        new List<PlayerItemUpgrade>();

    public string ItemName => itemName;
    public string Description => description;
    public Sprite Icon => icon;
    public Color ItemColor => itemColor;
    public PlayerItemType ItemType => itemType;
    public IReadOnlyList<PlayerItemUpgrade> Upgrades => upgrades;

    // Solo los items básicos pueden acumularse.
    public bool IsStackable =>
        itemType == PlayerItemType.Basico && stackable;

    // Si no es stackeable, su máximo siempre será 1.
    public int MaxStackCount =>
        IsStackable ? Mathf.Max(1, maxStackCount) : 1;

    private void OnValidate()
    {
        maxStackCount = Mathf.Max(1, maxStackCount);

        if (upgrades == null)
            return;

        foreach (PlayerItemUpgrade upgrade in upgrades)
        {
            if (upgrade == null)
                continue;

            upgrade.amount = Mathf.Max(0f, upgrade.amount);
        }
    }
}
