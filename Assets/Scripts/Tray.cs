using System.Linq;
using UnityEngine;

/// <summary>What the player is carrying. Finished items wait here until they are served.</summary>
public class Tray : MonoBehaviour
{
    private const string NormalTitle = "YOUR TRAY";
    private const string ServeTitle = "TAP THE CUSTOMER TO SERVE";

    [SerializeField] private GameManager game;
    [SerializeField] private TraySlot[] slots;
    [SerializeField] private TextMesh title;
    [SerializeField] private Color normalTitleColor = Color.white, serveTitleColor = Color.yellow;

    public bool HasSpace => slots.Any(slot => slot.Item == null);
    public TraySlot[] Slots => slots;

    private void Update()
    {
        // Point the player at the customer as soon as something on the tray can be served.
        bool canServe = game.IsPlaying && game.Seats.Any(seat => !seat.IsFree && seat.Customer.CanBeServed);
        title.text = canServe ? ServeTitle : NormalTitle;
        title.color = canServe ? serveTitleColor : normalTitleColor;
    }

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
