using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Walks in, sits, waits for their order, then leaves happy or annoyed.</summary>
public class Customer : MonoBehaviour
{
    private enum CustomerState { WalkingIn, Waiting, Reacting, WalkingOut }

    [SerializeField] private SpriteRenderer head;
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private SpriteRenderer mouth;
    [SerializeField] private Sprite happyMouth, calmMouth, annoyedMouth;
    [SerializeField] private GameObject orderBubble;
    [SerializeField] private SpriteRenderer orderIcon;
    [SerializeField] private TextMesh orderLabel;
    [Tooltip("Says who the customer is, or \"tap to serve\" when something they need is on the tray.")]
    [SerializeField] private TextMesh tableLabel;
    [SerializeField] private Color nameColor = Color.white, serveColor = Color.yellow;
    [SerializeField] private Transform patienceFill;
    [SerializeField] private SpriteRenderer patienceFillColor;
    [SerializeField] private Color fullColor = Color.green, halfColor = Color.yellow, emptyColor = Color.red;
    [SerializeField] private Color annoyedSkin = Color.red;

    private GameManager game;
    private Seat seat;
    private SpriteRenderer[] orderIcons;
    private bool[] received;
    private CustomerState state;
    private Vector3 exit;
    private float patienceSeconds;
    private float patienceLeft;
    private float reactTimer;
    private float wobbleTimer;

    public CustomerTypeData Type { get; private set; }
    public MenuItemData[] Order { get; private set; }
    public IEnumerable<MenuItemData> StillNeeds => Order.Where((item, i) => !received[i]);
    public bool IsWaiting => state == CustomerState.Waiting;
    public bool CanBeServed => IsWaiting && StillNeeds.Any(item => game.Tray.Count(item) > 0);
    public float PatienceFraction => Mathf.Clamp01(patienceLeft / patienceSeconds);

    public void Arrive(GameManager gameManager, CustomerTypeData type, Seat seatToTake, MenuItemData[] order, float patience, Vector3 exitPoint)
    {
        game = gameManager;
        seat = seatToTake;
        seat.Take(this);
        Type = type;
        Order = order;
        received = new bool[order.Length];
        patienceSeconds = patienceLeft = patience;
        exit = exitPoint;
        state = CustomerState.WalkingIn;

        body.color = type.shirtColor;
        ShowOrder();
        orderBubble.SetActive(false);
        tableLabel.gameObject.SetActive(false);
        mouth.sprite = calmMouth;
    }

    /// <summary>Takes one item and fades its picture in the bubble.</summary>
    public void Receive(MenuItemData item)
    {
        int index = 0;
        while (Order[index] != item || received[index]) index++;
        received[index] = true;
        orderIcons[index].color = Color.Lerp(item.color, Color.white, 0.8f);
    }

    /// <summary>A little shake to say "that is not what I asked for".</summary>
    public void Refuse() => wobbleTimer = game.Feel.refuseShakeSeconds;

    public void LeaveHappy()
    {
        mouth.sprite = happyMouth;
        React();
    }

    private void LeaveAnnoyed()
    {
        mouth.sprite = annoyedMouth;
        head.color = annoyedSkin;
        React();
        game.CustomerLeftAnnoyed(this);
    }

    private void React()
    {
        orderBubble.SetActive(false);
        tableLabel.gameObject.SetActive(false);
        reactTimer = game.Feel.reactSeconds;
        state = CustomerState.Reacting;
    }

    private void Update()
    {
        if (!game.IsPlaying) return;

        switch (state)
        {
            case CustomerState.WalkingIn:
                if (WalkTo(seat.transform.position))
                {
                    state = CustomerState.Waiting;
                    orderBubble.SetActive(true);
                    tableLabel.gameObject.SetActive(true);
                    UpdatePatienceBar();
                }
                break;

            case CustomerState.Waiting:
                patienceLeft -= Time.deltaTime;
                UpdatePatienceBar();
                Wobble();
                UpdateTableLabel();
                if (patienceLeft <= 0f) LeaveAnnoyed();
                break;

            case CustomerState.Reacting:
                reactTimer -= Time.deltaTime;
                float hop = Mathf.Abs(Mathf.Sin(reactTimer / game.Feel.reactSeconds * Mathf.PI * 2f)) * game.Feel.reactHopHeight;
                transform.position = seat.transform.position + Vector3.up * hop;
                if (reactTimer <= 0f)
                {
                    seat.Free();
                    state = CustomerState.WalkingOut;
                }
                break;

            case CustomerState.WalkingOut:
                if (WalkTo(exit)) Destroy(gameObject);
                break;
        }
    }

    /// <summary>One picture for each item, side by side in the bubble.</summary>
    private void ShowOrder()
    {
        orderLabel.text = Order.Length == 1 ? Order[0].displayName : $"{Order.Length} items";
        orderIcons = new SpriteRenderer[Order.Length];
        for (int i = 0; i < Order.Length; i++)
        {
            orderIcons[i] = i == 0 ? orderIcon : Instantiate(orderIcon, orderIcon.transform.parent);
            orderIcons[i].sprite = Order[i].icon;
            orderIcons[i].color = Order[i].color;
        }

        // Share the bubble's width between the pictures.
        float space = 1.6f / Order.Length;
        for (int i = 0; i < Order.Length; i++)
        {
            Transform icon = orderIcons[i].transform;
            icon.localScale *= Mathf.Min(1f, space);
            icon.localPosition += Vector3.right * (space * (i - (Order.Length - 1) / 2f));
        }
    }

    private void UpdateTableLabel()
    {
        bool canServe = CanBeServed;
        tableLabel.text = canServe ? "tap to serve" : Type.displayName;
        tableLabel.color = canServe ? serveColor : nameColor;
    }

    private bool WalkTo(Vector3 target)
    {
        transform.position = Vector3.MoveTowards(transform.position, target, game.Feel.walkSpeed * Time.deltaTime);
        return transform.position == target;
    }

    private void Wobble()
    {
        wobbleTimer = Mathf.Max(0f, wobbleTimer - Time.deltaTime);
        // Shake when refused, and tremble a little when patience is almost gone.
        float strength = wobbleTimer > 0f ? game.Feel.refuseShakeSize
            : PatienceFraction < game.Feel.trembleBelow ? game.Feel.trembleSize : 0f;
        transform.position = seat.transform.position + Vector3.right * (Mathf.Sin(Time.time * 45f) * strength);
    }

    private void UpdatePatienceBar()
    {
        float left = PatienceFraction;
        patienceFill.localScale = new Vector3(left, 1f, 1f);
        patienceFillColor.color = left > 0.5f
            ? Color.Lerp(halfColor, fullColor, (left - 0.5f) * 2f)
            : Color.Lerp(emptyColor, halfColor, left * 2f);
        mouth.sprite = left < game.Feel.annoyedFaceBelow ? annoyedMouth : calmMouth;
    }
}
