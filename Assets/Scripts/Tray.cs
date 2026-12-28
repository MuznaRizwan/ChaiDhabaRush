using System.Linq;
using UnityEngine;

/// <summary>What the player is carrying. Finished items wait here until they are served.</summary>
public class Tray : MonoBehaviour
{
    [SerializeField] private TraySlot[] slots;

    public bool HasSpace => slots.Any(slot => slot.Item == null);
    public TraySlot[] Slots => slots;

    public int Count(MenuItemData item) => slots.Count(slot => slot.Item == item);

    public bool TryAdd(MenuItemData item)
    {
        TraySlot empty = slots.FirstOrDefault(slot => slot.Item == null);
        if (empty == null) return false;
        empty.SetItem(item);
        return true;
    }

    public bool TryTake(MenuItemData item)
    {
        TraySlot match = slots.FirstOrDefault(slot => slot.Item == item);
        if (match == null) return false;
        match.SetItem(null);
        return true;
    }

    public void Clear()
    {
        foreach (TraySlot slot in slots) slot.SetItem(null);
    }
}
