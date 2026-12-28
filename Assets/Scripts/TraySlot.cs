using UnityEngine;

/// <summary>One place on the tray. Tapping a full slot throws the item away.</summary>
public class TraySlot : MonoBehaviour, ITappable
{
    [SerializeField] private GameManager game;
    [SerializeField] private SpriteRenderer icon;

    public MenuItemData Item { get; private set; }

    public void SetItem(MenuItemData item)
    {
        Item = item;
        icon.enabled = item != null;
        if (item == null) return;
        icon.sprite = item.icon;
        icon.color = item.color;
    }

    public void OnTap()
    {
        if (!game.IsPlaying || Item == null) return;
        SetItem(null);
        game.ShowMessage("Binned", transform.position + Vector3.up * 0.6f, Color.white);
        game.Sfx.Wrong();
    }
}
