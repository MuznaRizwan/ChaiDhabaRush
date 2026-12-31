using System.Collections.Generic;
using UnityEngine;

/// <summary>Shows the money, timer and annoyed count, and the start and result screens.</summary>
public class Hud : MonoBehaviour
{
    // Room for three full-size faces. More than three shrink to fit the same row.
    private const float FaceSpacing = 0.72f;
    private const float FaceRowWidth = 3f * FaceSpacing;

    [SerializeField] private GameManager game;
    [SerializeField] private TextMesh levelLabel;
    [SerializeField] private TextMesh moneyLabel;
    [SerializeField] private TextMesh timeLabel;
    [Tooltip("Hidden in the scene. It is copied once for each annoyed customer the level allows.")]
    [SerializeField] private SpriteRenderer faceTemplate;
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
    [SerializeField] private TextMesh continueLabel;
    [SerializeField] private Color winColor = Color.green, loseColor = Color.red;

    private readonly List<SpriteRenderer> annoyedFaces = new();
    private float bannerTimer;

    private void Update()
    {
        int target = game.Level.moneyTarget;
        moneyLabel.text = $"Rs {game.Money} / {target}";
        moneyLabel.color = game.Money >= target ? goodText : normalText;

        int seconds = Mathf.CeilToInt(game.TimeLeft);
        timeLabel.text = $"{seconds / 60}:{seconds % 60:00}";
        timeLabel.color = seconds <= game.Feel.lowTimeSeconds ? urgentText : normalText;

        for (int i = 0; i < annoyedFaces.Count; i++)
        {
            annoyedFaces[i].color = i < game.Annoyed ? faceOn : faceOff;
        }

        bannerTimer -= Time.deltaTime;
        rushBanner.SetActive(bannerTimer > 0f && game.IsPlaying);
    }

    public void ShowStart(GameManager current)
    {
        LevelData level = current.Level;
        levelLabel.text = $"Level {current.LevelNumber}";
        goalLabel.text = $"Level {current.LevelNumber} of {current.LevelCount}\n" +
                         $"Earn Rs {level.moneyTarget} in {level.durationSeconds:0} seconds.\n" +
                         (level.maxAnnoyed == 1 ? "If 1 customer leaves annoyed, you lose."
                                                : $"If {level.maxAnnoyed} customers leave annoyed, you lose.");
        BuildFaces(level.maxAnnoyed);
        startScreen.SetActive(true);
        resultScreen.SetActive(false);
    }

    /// <summary>Makes one face for each annoyed customer the level allows.</summary>
    private void BuildFaces(int count)
    {
        foreach (SpriteRenderer face in annoyedFaces) Destroy(face.gameObject);
        annoyedFaces.Clear();

        float spacing = Mathf.Min(FaceSpacing, FaceRowWidth / count);
        Vector3 first = faceTemplate.transform.localPosition + Vector3.left * ((FaceSpacing - spacing) / 2f);
        for (int i = 0; i < count; i++)
        {
            SpriteRenderer face = Instantiate(faceTemplate, faceTemplate.transform.parent);
            face.transform.localPosition = first + Vector3.right * (spacing * i);
            face.transform.localScale *= spacing / FaceSpacing;
            face.gameObject.SetActive(true);
            annoyedFaces.Add(face);
        }
    }

    public void ShowGame()
    {
        bannerTimer = 0f;
        startScreen.SetActive(false);
        resultScreen.SetActive(false);
    }

    public void ShowRushBanner() => bannerTimer = game.Feel.rushBannerSeconds;

    public void ShowResult(GameManager result)
    {
        bool won = result.State == GameManager.GameState.Won;
        int target = result.Level.moneyTarget;

        resultTitle.text = won ? "You win!" : "You lose";
        resultTitle.color = won ? winColor : loseColor;
        if (won) resultReason.text = result.IsLastLevel ? "That was the last level. Well done!" : "The dhaba made its money today.";
        else if (result.Annoyed >= result.Level.maxAnnoyed) resultReason.text = "Too many customers left annoyed.";
        else resultReason.text = $"Time is up, Rs {target - result.Money} short.";
        resultStats.text = $"Money: Rs {result.Money} / {target}\nServed: {result.Served}\nLeft annoyed: {result.Annoyed}";
        continueLabel.text = !won ? "Try again" : result.IsLastLevel ? "Back to level 1" : "Next level";
        resultScreen.SetActive(true);
    }
}
