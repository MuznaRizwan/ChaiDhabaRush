using UnityEngine;

/// <summary>Shows the money, timer and annoyed count, and the start and result screens.</summary>
public class Hud : MonoBehaviour
{
    private const float BannerSeconds = 2f;

    [SerializeField] private GameManager game;
    [SerializeField] private TextMesh moneyLabel;
    [SerializeField] private TextMesh timeLabel;
    [SerializeField] private SpriteRenderer[] annoyedFaces;
    [SerializeField] private Color normalText = Color.white, goodText = Color.green, urgentText = Color.red;
    [SerializeField] private Color faceOff = Color.gray, faceOn = Color.red;
    [SerializeField] private GameObject rushBanner;

    [Header("Screens")]
    [SerializeField] private GameObject startScreen;
    [SerializeField] private TextMesh goalLabel;
    [SerializeField] private GameObject resultScreen;
    [SerializeField] private TextMesh resultTitle;
    [SerializeField] private TextMesh resultReason;
    [SerializeField] private TextMesh resultStats;
    [SerializeField] private Color winColor = Color.green, loseColor = Color.red;

    private float bannerTimer;

    private void Update()
    {
        int target = game.Level.moneyTarget;
        moneyLabel.text = $"Rs {game.Money} / {target}";
        moneyLabel.color = game.Money >= target ? goodText : normalText;

        int seconds = Mathf.CeilToInt(game.TimeLeft);
        timeLabel.text = $"{seconds / 60}:{seconds % 60:00}";
        timeLabel.color = seconds <= 10 ? urgentText : normalText;

        for (int i = 0; i < annoyedFaces.Length; i++)
        {
            annoyedFaces[i].color = i < game.Annoyed ? faceOn : faceOff;
        }

        bannerTimer -= Time.deltaTime;
        rushBanner.SetActive(bannerTimer > 0f && game.IsPlaying);
    }

    public void ShowStart(LevelData level)
    {
        goalLabel.text = $"Earn Rs {level.moneyTarget} in {level.durationSeconds:0} seconds.\n" +
                         $"If {level.maxAnnoyed} customers leave annoyed, you lose.";
        startScreen.SetActive(true);
        resultScreen.SetActive(false);
    }

    public void ShowGame()
    {
        bannerTimer = 0f;
        startScreen.SetActive(false);
        resultScreen.SetActive(false);
    }

    public void ShowRushBanner() => bannerTimer = BannerSeconds;

    public void ShowResult(GameManager result)
    {
        bool won = result.State == GameManager.GameState.Won;
        int target = result.Level.moneyTarget;

        resultTitle.text = won ? "You win!" : "You lose";
        resultTitle.color = won ? winColor : loseColor;
        if (won) resultReason.text = "The dhaba made its money today.";
        else if (result.Annoyed >= result.Level.maxAnnoyed) resultReason.text = "Too many customers left annoyed.";
        else resultReason.text = $"Time is up, Rs {target - result.Money} short.";
        resultStats.text = $"Money: Rs {result.Money} / {target}\nServed: {result.Served}\nLeft annoyed: {result.Annoyed}";
        resultScreen.SetActive(true);
    }
}
