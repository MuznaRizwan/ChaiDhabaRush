using System.Collections.Generic;
using UnityEngine;

/// <summary>One thing the dhaba sells. Edit the assets in Assets/Data to rebalance the menu.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Menu Item")]
public class MenuItemData : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public Color color = Color.white;
    public float cookSeconds;
    public int price;

    /// <summary>Everything that would break this item, in words. Empty when the data is fine.</summary>
    public IEnumerable<string> Problems()
    {
        if (string.IsNullOrEmpty(displayName)) yield return $"{name}: Display Name is empty.";
        if (icon == null) yield return $"{name}: Icon is empty.";
        if (cookSeconds <= 0f) yield return $"{name}: Cook Seconds must be above 0.";
        if (price <= 0) yield return $"{name}: Price must be above 0.";
    }
}
