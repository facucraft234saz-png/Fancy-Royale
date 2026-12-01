
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

[CustomEditor(typeof(PlayerItem))]
public class PlayerItemEditor : Editor
{
    private SerializedProperty itemName;
    private SerializedProperty description;
    private SerializedProperty icon;
    private SerializedProperty itemColor;
    private SerializedProperty itemType;
    private SerializedProperty stackable;
    private SerializedProperty maxStackCount;
    private SerializedProperty upgrades;

    private ReorderableList upgradeList;

    private static readonly PlayerItemStat[] basicStats =
    {
        PlayerItemStat.Velocidad,
        PlayerItemStat.Aceleracion,
        PlayerItemStat.Desaceleracion,
        PlayerItemStat.Gravedad,
        PlayerItemStat.FuerzaSalto,
        PlayerItemStat.SaltosMaximos
    };

    private static readonly PlayerItemStat[] armorStats =
    {
        PlayerItemStat.VidaMaxima,
        PlayerItemStat.EscudoMaximo
    };

    private void OnEnable()
    {
        itemName = serializedObject.FindProperty("itemName");
        description = serializedObject.FindProperty("description");
        icon = serializedObject.FindProperty("icon");
        itemColor = serializedObject.FindProperty("itemColor");
        itemType = serializedObject.FindProperty("itemType");
        stackable = serializedObject.FindProperty("stackable");
        maxStackCount = serializedObject.FindProperty("maxStackCount");
        upgrades = serializedObject.FindProperty("upgrades");

        upgradeList = new ReorderableList(
            serializedObject,
            upgrades,
            true,
            true,
            true,
            true
        );

        upgradeList.drawHeaderCallback = rect =>
        {
            EditorGUI.LabelField(
                rect,
                "MEJORAS DEL ITEM",
                EditorStyles.boldLabel
            );
        };

        upgradeList.elementHeightCallback = index =>
        {
            return EditorGUIUtility.singleLineHeight * 4f + 12f;
        };

        upgradeList.drawElementCallback = DrawUpgradeElement;

        upgradeList.onAddCallback = list =>
        {
            int index = upgrades.arraySize;
            upgrades.InsertArrayElementAtIndex(index);

            SerializedProperty element =
                upgrades.GetArrayElementAtIndex(index);

            element.FindPropertyRelative("amount").floatValue = 1f;
            element.FindPropertyRelative("valueType").enumValueIndex = 0;

            PlayerItemStat[] availableStats = GetAvailableStats();

            if (availableStats.Length > 0)
            {
                element.FindPropertyRelative("stat").enumValueIndex =
                    (int)availableStats[0];
            }
        };
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.Space(5);

        EditorGUILayout.LabelField(
            "IDENTIDAD",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            itemName,
            new GUIContent("Nombre")
        );

        EditorGUILayout.PropertyField(
            description,
            new GUIContent("Descripción")
        );

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField(
            "ASPECTO",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            icon,
            new GUIContent("Icono")
        );

        EditorGUILayout.PropertyField(
            itemColor,
            new GUIContent("Color")
        );

        EditorGUILayout.Space(10);

        EditorGUILayout.LabelField(
            "CONFIGURACIÓN",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            itemType,
            new GUIContent("Tipo de item")
        );

        PlayerItemType selectedType =
            (PlayerItemType)itemType.enumValueIndex;

        EditorGUILayout.Space(5);

        if (selectedType == PlayerItemType.Basico)
        {
            EditorGUILayout.HelpBox(
                "Los items básicos pueden mejorar atributos " +
                "de movimiento y salto.",
                MessageType.Info
            );

            EditorGUILayout.Space(5);

            EditorGUILayout.LabelField(
                "STACK / ACUMULACIÓN",
                EditorStyles.boldLabel
            );

            EditorGUILayout.PropertyField(
                stackable,
                new GUIContent("Stackeable")
            );

            if (stackable.boolValue)
            {
                EditorGUILayout.PropertyField(
                    maxStackCount,
                    new GUIContent("Máximo de copias")
                );

                maxStackCount.intValue = Mathf.Max(
                    1,
                    maxStackCount.intValue
                );
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Este item solo podrá recolectarse una vez.",
                    MessageType.None
                );
            }
        }
        else
        {
            EditorGUILayout.HelpBox(
                "Las armaduras solamente pueden aumentar " +
                "la vida máxima y el escudo máximo. " +
                "No utilizan acumulación.",
                MessageType.Info
            );
        }

        EditorGUILayout.Space(8);

        upgradeList.DoLayoutList();

        EditorGUILayout.Space(5);

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawUpgradeElement(
        Rect rect,
        int index,
        bool isActive,
        bool isFocused)
    {
        SerializedProperty element =
            upgrades.GetArrayElementAtIndex(index);

        SerializedProperty stat =
            element.FindPropertyRelative("stat");

        SerializedProperty valueType =
            element.FindPropertyRelative("valueType");

        SerializedProperty amount =
            element.FindPropertyRelative("amount");

        PlayerItemStat[] availableStats = GetAvailableStats();

        if (availableStats.Length == 0)
            return;

        rect.y += 4f;

        float line = EditorGUIUtility.singleLineHeight;
        float spacing = 3f;

        Rect statRect = new Rect(
            rect.x,
            rect.y,
            rect.width,
            line
        );

        string[] statNames = new string[availableStats.Length];

        for (int i = 0; i < availableStats.Length; i++)
            statNames[i] = GetStatName(availableStats[i]);

        int currentIndex = System.Array.IndexOf(
            availableStats,
            (PlayerItemStat)stat.enumValueIndex
        );

        if (currentIndex < 0)
            currentIndex = 0;

        int selectedIndex = EditorGUI.Popup(
            statRect,
            "Atributo",
            currentIndex,
            statNames
        );

        stat.enumValueIndex = (int)availableStats[selectedIndex];

        rect.y += line + spacing;

        bool supportsPercentage =
            IsFloatStat((PlayerItemStat)stat.enumValueIndex);

        if (supportsPercentage)
        {
            Rect typeRect = new Rect(
                rect.x,
                rect.y,
                rect.width,
                line
            );

            EditorGUI.PropertyField(
                typeRect,
                valueType,
                new GUIContent("Tipo de mejora")
            );

            rect.y += line + spacing;
        }
        else
        {
            valueType.enumValueIndex =
                (int)PlayerItemValueType.CantidadFija;
        }

        Rect amountRect = new Rect(
            rect.x,
            rect.y,
            rect.width,
            line
        );

        amount.floatValue = Mathf.Max(
            0f,
            EditorGUI.FloatField(
                amountRect,
                "Cantidad",
                amount.floatValue
            )
        );
    }

    private PlayerItemStat[] GetAvailableStats()
    {
        return (PlayerItemType)itemType.enumValueIndex ==
               PlayerItemType.Basico
            ? basicStats
            : armorStats;
    }

    private bool IsFloatStat(PlayerItemStat stat)
    {
        return stat == PlayerItemStat.Velocidad ||
               stat == PlayerItemStat.Aceleracion ||
               stat == PlayerItemStat.Desaceleracion ||
               stat == PlayerItemStat.Gravedad ||
               stat == PlayerItemStat.FuerzaSalto;
    }

    private string GetStatName(PlayerItemStat stat)
    {
        switch (stat)
        {
            case PlayerItemStat.Velocidad: return "Velocidad";
            case PlayerItemStat.Aceleracion: return "Aceleración";
            case PlayerItemStat.Desaceleracion: return "Desaceleración";
            case PlayerItemStat.Gravedad: return "Gravedad";
            case PlayerItemStat.FuerzaSalto: return "Fuerza de salto";
            case PlayerItemStat.SaltosMaximos: return "Saltos máximos";
            case PlayerItemStat.VidaMaxima: return "Vida máxima";
            case PlayerItemStat.EscudoMaximo: return "Escudo máximo";
            default: return "Desconocido";
        }
    }
}
