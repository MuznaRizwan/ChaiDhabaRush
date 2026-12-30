using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Runs the level: customers arriving, money, the timer, and winning or losing.</summary>
public class GameManager : MonoBehaviour
{
    public enum GameState { NotStarted, Playing, Won, Lost }

    [SerializeField] private LevelData level;
    [SerializeField] private GameFeelData feel;
    [SerializeField] private Seat[] seats;
    [SerializeField] private CookingStation[] stations;
    [SerializeField] private Tray tray;
    [SerializeField] private Customer customerPrefab;
    [SerializeField] private FloatingText floatingTextPrefab;
    [SerializeField] private Transform customerParent;
    [SerializeField] private Transform entrance;
    [SerializeField] private Transform exit;
    [SerializeField] private Hud hud;
    [SerializeField] private Sfx sfx;

    private float nextCustomerTimer;
    private bool dataIsFine;

    public GameState State { get; private set; }
    public bool IsPlaying => State == GameState.Playing;
    public LevelData Level => level;
    public GameFeelData Feel => feel;
    public Seat[] Seats => seats;
    public CookingStation[] Stations => stations;
    public Tray Tray => tray;
    public Sfx Sfx => sfx;
    public float TimeLeft { get; private set; }
    public int Money { get; private set; }
    public int Served { get; private set; }
    public int Annoyed { get; private set; }
    public bool IsRush { get; private set; }

    private void Start()
    {
        List<string> problems = level.Problems().Concat(feel.Problems()).ToList();
        foreach (string problem in problems) Debug.LogError(problem);
        dataIsFine = problems.Count == 0;

        TimeLeft = level.durationSeconds;
        tray.Clear();
        hud.ShowStart(level);
    }

    /// <summary>Called by the Start and Play again buttons.</summary>
    public void StartLevel()
    {
        if (!dataIsFine) return; // Start has already said what is wrong.

        foreach (Transform child in customerParent) Destroy(child.gameObject);
        foreach (Seat seat in seats) seat.Free();
        foreach (CookingStation station in stations) station.ResetStation();
        tray.Clear();

        TimeLeft = level.durationSeconds;
        Money = Served = Annoyed = 0;
        IsRush = false;
        nextCustomerTimer = level.firstCustomerSeconds;
        State = GameState.Playing;
        hud.ShowGame();
        sfx.Tap();
    }

    private void Update()
    {
        if (!IsPlaying) return;

        TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
        if (!IsRush && TimeLeft <= level.rushStartsAt) StartRush();
        if (TimeLeft > level.lastArrivalSeconds) UpdateArrivals();
        if (TimeLeft <= 0f) EndLevel(Money >= level.moneyTarget);
    }

    private void StartRush()
    {
        IsRush = true;
        hud.ShowRushBanner();
        sfx.Rush();
    }

    private void UpdateArrivals()
    {
        nextCustomerTimer -= Time.deltaTime;
        if (nextCustomerTimer > 0f) return;

        List<Seat> freeSeats = seats.Where(seat => seat.IsFree).ToList();
        if (freeSeats.Count == 0) return;

        Seat seat = freeSeats[Random.Range(0, freeSeats.Count)];
        CustomerTypeData type = level.PickCustomer();
        var order = new MenuItemData[type.orderSize];
        for (int i = 0; i < order.Length; i++) order[i] = level.menu[Random.Range(0, level.menu.Length)];
        float patience = (IsRush ? level.rushPatienceSeconds : level.patienceSeconds) * type.patienceMultiplier;
        Customer customer = Instantiate(customerPrefab, entrance.position, Quaternion.identity, customerParent);
        customer.Arrive(this, type, seat, order, patience, exit.position);
        nextCustomerTimer = IsRush ? level.rushSecondsBetweenCustomers : level.secondsBetweenCustomers;
    }

    /// <summary>Hands over everything on the tray that this customer still needs. They pay when the order is complete.</summary>
    public void TryServe(Customer customer)
    {
        if (!customer.IsWaiting) return;

        if (!customer.CanBeServed)
        {
            customer.Refuse();
            sfx.Wrong();
            return;
        }

        foreach (MenuItemData item in customer.StillNeeds.ToList())
        {
            if (tray.TryTake(item)) customer.Receive(item);
        }
        if (customer.StillNeeds.Any())
        {
            sfx.Tap();
            return;
        }

        int tip = Scoring.Tip(level.maxTip, customer.Type.tipMultiplier, customer.PatienceFraction);
        int pay = Scoring.Pay(customer.Order, tip);
        Money += pay;
        Served++;
        ShowMessage($"+Rs {pay}", customer.transform.position + Vector3.up * 1.3f, Color.white);
        customer.StartEating();
        sfx.Serve();
    }

    public void CustomerLeftAnnoyed(Customer customer)
    {
        Annoyed++;
        ShowMessage("Too slow!", customer.transform.position + Vector3.up * 1.3f, new Color(1f, 0.55f, 0.45f));
        sfx.Annoyed();
        if (Annoyed >= level.maxAnnoyed) EndLevel(false);
    }

    public void ShowMessage(string message, Vector3 position, Color color)
    {
        Instantiate(floatingTextPrefab, position, Quaternion.identity).Show(message, color, feel);
    }

    private void EndLevel(bool won)
    {
        State = won ? GameState.Won : GameState.Lost;
        hud.ShowResult(this);
        if (won) sfx.Win();
        else sfx.Lose();
    }
}
