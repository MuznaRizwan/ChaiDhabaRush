using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Shows one customer: walking, the order bubble, the face. CustomerStateMachine decides the state.</summary>
public class Customer : MonoBehaviour
{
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
    private CustomerStateMachine states;
    private Vector3 exit;
    private float reactTimer;
    private float wobbleTimer;

    public CustomerTypeData Type { get; private set; }
    public MenuItemData[] Order { get; private set; }
    public IEnumerable<MenuItemData> StillNeeds => Order.Where((item, i) => !received[i]);
    public bool IsWaiting => states.State == CustomerState.Waiting;
    public bool CanBeServed => IsWaiting && StillNeeds.Any(item => game.Tray.Count(item) > 0);
    public float PatienceFraction => states.PatienceFraction;

    public void Arrive(GameManager gameManager, CustomerTypeData type, Seat seatToTake, MenuItemData[] order, float patience, Vector3 exitPoint)
    {
        game = gameManager;
        seat = seatToTake;
        seat.Take(this);
        Type = type;
        Order = order;
        received = new bool[order.Length];
        exit = exitPoint;
        states = new CustomerStateMachine(patience, type.eatSeconds);
        states.Changed += ShowState;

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

    /// <summary>Called when the order is complete and paid for.</summary>
    public void StartEating() => states.StartEating();

    /// <summary>What to show once, at the moment the state changes.</summary>
    private void ShowState(CustomerState state)
    {
        bool waiting = state == CustomerState.Waiting;
        orderBubble.SetActive(waiting);
        tableLabel.gameObject.SetActive(waiting);

        switch (state)
        {
            case CustomerState.Waiting:
                UpdatePatienceBar();
                UpdateTableLabel();
                break;

            case CustomerState.Eating:
                mouth.sprite = happyMouth;
                break;

            case CustomerState.LeavingHappy:
                seat.Free();
                break;

            case CustomerState.LeavingAngry:
                mouth.sprite = annoyedMouth;
                head.color = annoyedSkin;
                reactTimer = game.Feel.reactSeconds;
                game.CustomerLeftAnnoyed(this);
                break;
        }
    }

    /// <summary>What to do on every frame of each state.</summary>
    private void Update()
    {
        if (!game.IsPlaying) return;

        states.Tick(Time.deltaTime);
        switch (states.State)
        {
            case CustomerState.Arriving:
                if (WalkTo(seat.transform.position)) states.SitDown();
                break;

            case CustomerState.Waiting:
                UpdatePatienceBar();
                UpdateTableLabel();
                Wobble();
                break;

            case CustomerState.Eating:
                Hop();
                break;

            case CustomerState.LeavingHappy:
                WalkOut();
                break;

            case CustomerState.LeavingAngry:
                if (reactTimer > 0f) ShowAnger();
                else WalkOut();
                break;
        }
    }

    private void ShowAnger()
    {
        reactTimer -= Time.deltaTime;
        Hop();
        if (reactTimer <= 0f) seat.Free();
    }

    private void Hop()
    {
        float height = Mathf.Abs(Mathf.Sin(Time.time * 10f)) * game.Feel.reactHopHeight;
        transform.position = seat.transform.position + Vector3.up * height;
    }

    private void WalkOut()
    {
        if (WalkTo(exit)) Destroy(gameObject);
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
