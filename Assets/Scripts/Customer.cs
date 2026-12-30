using UnityEngine;

/// <summary>Walks in, sits, waits for one item, then leaves happy or annoyed.</summary>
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
    [Tooltip("Shown when this customer's order is on the tray.")]
    [SerializeField] private GameObject serveHint;
    [SerializeField] private Transform patienceFill;
    [SerializeField] private SpriteRenderer patienceFillColor;
    [SerializeField] private Color fullColor = Color.green, halfColor = Color.yellow, emptyColor = Color.red;
    [SerializeField] private Color annoyedSkin = Color.red;
    [SerializeField] private Color[] shirtColors;

    private GameManager game;
    private Seat seat;
    private CustomerState state;
    private Vector3 exit;
    private float patienceSeconds;
    private float patienceLeft;
    private float reactTimer;
    private float wobbleTimer;

    public MenuItemData Order { get; private set; }
    public bool IsWaiting => state == CustomerState.Waiting;
    public bool CanBeServed => IsWaiting && game.Tray.Count(Order) > 0;
    public float PatienceFraction => Mathf.Clamp01(patienceLeft / patienceSeconds);

    public void Arrive(GameManager gameManager, Seat seatToTake, MenuItemData order, float patience, Vector3 exitPoint)
    {
        game = gameManager;
        seat = seatToTake;
        seat.Take(this);
        Order = order;
        patienceSeconds = patienceLeft = patience;
        exit = exitPoint;
        state = CustomerState.WalkingIn;

        body.color = shirtColors[Random.Range(0, shirtColors.Length)];
        orderIcon.sprite = order.icon;
        orderIcon.color = order.color;
        orderLabel.text = order.displayName;
        orderBubble.SetActive(false);
        serveHint.SetActive(false);
        mouth.sprite = calmMouth;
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
        serveHint.SetActive(false);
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
                    UpdatePatienceBar();
                }
                break;

            case CustomerState.Waiting:
                patienceLeft -= Time.deltaTime;
                UpdatePatienceBar();
                Wobble();
                serveHint.SetActive(CanBeServed);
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
