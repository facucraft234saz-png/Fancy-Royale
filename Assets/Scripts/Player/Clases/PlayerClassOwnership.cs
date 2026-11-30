
using System.Collections.Generic;
using UnityEngine;

public static class PlayerClassOwnership
{
    private const string OWNED_CLASSES_KEY =
        "Player_Owned_Classes";

    // =====================================
    // CONSULTAR SI UNA CLASE ESTA ADQUIRIDA
    // =====================================

    public static bool IsOwned(PlayerArchetype archetype)
    {
        if (archetype == null)
            return false;

        // Las clases gratuitas siempre están desbloqueadas.
        if (archetype.unlockedByDefault)
            return true;

        List<string> ownedClasses = GetOwnedClassIds();

        return ownedClasses.Contains(archetype.archetypeId);
    }

    // =====================================
    // COMPRAR / DESBLOQUEAR CLASE
    // =====================================

    public static bool UnlockClass(PlayerArchetype archetype)
    {
        if (archetype == null)
            return false;

        if (IsOwned(archetype))
            return true;

        List<string> ownedClasses = GetOwnedClassIds();

        ownedClasses.Add(archetype.archetypeId);

        SaveOwnedClasses(ownedClasses);

        Debug.Log(
            "CLASE DESBLOQUEADA PERMANENTEMENTE: " +
            archetype.archetypeName
        );

        return true;
    }

    // =====================================
    // OBTENER CLASES ADQUIRIDAS
    // =====================================

    public static List<string> GetOwnedClassIds()
    {
        string savedData = PlayerPrefs.GetString(
            OWNED_CLASSES_KEY, ""
        );

        List<string> result = new List<string>();

        if (string.IsNullOrEmpty(savedData))
            return result;

        string[] ids = savedData.Split('|');

        foreach (string id in ids)
        {
            if (!string.IsNullOrEmpty(id) &&
                !result.Contains(id))
            {
                result.Add(id);
            }
        }

        return result;
    }

    // =====================================
    // GUARDAR CLASES ADQUIRIDAS
    // =====================================

    private static void SaveOwnedClasses(
        List<string> ownedClasses)
    {
        string savedData = string.Join(
            "|",
            ownedClasses
        );

        PlayerPrefs.SetString(
            OWNED_CLASSES_KEY,
            savedData
        );

        PlayerPrefs.Save();
    }
}
