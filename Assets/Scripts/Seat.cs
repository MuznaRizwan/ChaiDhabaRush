using UnityEngine;

/// <summary>A table with room for one customer. Tap it to serve whoever is sitting there.</summary>
public class Seat : MonoBehaviour, ITappable
{
    [SerializeField] private GameManager game;

    public Customer Customer { get; private set; }
    public bool IsFree => Customer == null;

    public void Take(Customer customer) => Customer = customer;

    public void Free() => Customer = null;

    public void OnTap()
    {
        if (game.IsPlaying && Customer != null) game.TryServe(Customer);
    }
}
