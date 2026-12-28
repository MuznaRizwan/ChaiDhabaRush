using UnityEngine;

/// <summary>One thing the dhaba sells. Edit the assets in Assets/Data to rebalance the menu.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Menu Item")]
public class MenuItemData : ScriptableObject
{
    public string displayName;
    public Sprite icon;
    public Color color = Color.white;
    [Min(0.1f)] public float cookSeconds = 2f;
    [Min(0)] public int price = 20;
}
