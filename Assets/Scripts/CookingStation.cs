using UnityEngine;

/// <summary>Makes one menu item. Tap to start, wait, then tap again to put it on the tray.</summary>
public class CookingStation : MonoBehaviour, ITappable
{
    public enum StationState { Idle, Cooking, Ready }

    [SerializeField] private GameManager game;
    [SerializeField] private MenuItemData item;
    [SerializeField] private SpriteRenderer icon;
    [SerializeField] private SpriteRenderer board;
    [SerializeField] private TextMesh nameLabel;
    [SerializeField] private TextMesh hintLabel;
    [SerializeField] private Transform progressBar;
    [SerializeField] private Transform progressFill;
    [SerializeField] private Color idleBoard = Color.white;
    [SerializeField] private Color readyBoard = Color.yellow;

    private float cookTimer;
    private Vector3 iconScale;

    public StationState State { get; private set; }
    public MenuItemData Item => item;

    private void Awake()
    {
        iconScale = icon.transform.localScale;
        icon.sprite = item.icon;
        nameLabel.text = $"{item.displayName}  Rs {item.price}";
        ResetStation();
    }

    public void ResetStation()
    {
        cookTimer = 0f;
        SetState(StationState.Idle);
    }

    public void OnTap()
    {
        if (!game.IsPlaying) return;

        if (State == StationState.Idle)
        {
            cookTimer = 0f;
            SetState(StationState.Cooking);
            game.Sfx.Tap();
        }
        else if (State == StationState.Ready)
        {
            if (game.Tray.TryAdd(item))
            {
                SetState(StationState.Idle);
                game.Sfx.Tap();
            }
            else
            {
                game.ShowMessage("Tray is full", transform.position + Vector3.up, Color.white);
                game.Sfx.Wrong();
            }
        }
    }

    private void Update()
    {
        if (!game.IsPlaying) return;

        if (State == StationState.Cooking)
        {
            cookTimer += Time.deltaTime;
            progressFill.localScale = new Vector3(Mathf.Clamp01(cookTimer / item.cookSeconds), 1f, 1f);
            if (cookTimer >= item.cookSeconds)
            {
                SetState(StationState.Ready);
                game.Sfx.Ready();
            }
        }
        else if (State == StationState.Ready)
        {
            // A small pulse so a finished item is easy to notice.
            icon.transform.localScale = iconScale * (1f + game.Feel.readyPulseSize * Mathf.Sin(Time.time * 9f));
        }
    }

    private void SetState(StationState newState)
    {
        State = newState;
        bool ready = State == StationState.Ready;
        icon.transform.localScale = iconScale;
        icon.color = ready ? item.color : Color.Lerp(item.color, idleBoard, 0.55f);
        board.color = ready ? readyBoard : idleBoard;
        progressBar.gameObject.SetActive(State == StationState.Cooking);
        progressFill.localScale = new Vector3(0f, 1f, 1f);
        hintLabel.text = State switch
        {
            StationState.Idle => "tap to make",
            StationState.Cooking => "",
            _ => "tap to take"
        };
    }
}
