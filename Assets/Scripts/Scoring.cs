using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Works out what a customer pays. Nothing else in the game calculates money.</summary>
public static class Scoring
{
    /// <summary>The tip is biggest at full patience (1) and shrinks to nothing as it runs out (0).</summary>
    public static int Tip(int maxTip, float tipMultiplier, float patienceFraction)
    {
        return Mathf.RoundToInt(maxTip * tipMultiplier * Mathf.Clamp01(patienceFraction));
    }

    public static int Pay(IEnumerable<MenuItemData> order, int tip) => order.Sum(item => item.price) + tip;
}
