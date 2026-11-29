
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerArchetypeDatabase",
    menuName = "Medieval Roguelike/Archetype Database"
)]
public class PlayerArchetypeDatabase : ScriptableObject
{
    [Header("AVAILABLE CLASSES")]
    public List<PlayerArchetype> archetypes =
        new List<PlayerArchetype>();

    public PlayerArchetype GetArchetype(string id)
    {
        foreach (PlayerArchetype archetype in archetypes)
        {
            if (archetype == null)
                continue;

            if (archetype.archetypeId == id)
                return archetype;
        }

        return null;
    }
}
