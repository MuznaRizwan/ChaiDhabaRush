using System.Collections.Generic;
using UnityEngine;

/// <summary>Every level in the order it is played. Add a level by making a Level asset and adding it here.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Level List")]
public class LevelListData : ScriptableObject
{
    public LevelData[] levels;

    /// <summary>Everything that would break the list, in words. Each level reports its own problems.</summary>
    public IEnumerable<string> Problems()
    {
        if (levels == null || levels.Length == 0)
        {
            yield return $"{name}: the Levels list is empty.";
            yield break;
        }
        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] == null) yield return $"{name}: row {i + 1} of Levels is empty.";
        }
    }
}
