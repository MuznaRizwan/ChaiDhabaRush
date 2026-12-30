using UnityEngine;

/// <summary>A short message that floats up, fades and removes itself.</summary>
public class FloatingText : MonoBehaviour
{
    [SerializeField] private TextMesh label;
    [SerializeField] private SpriteRenderer back;

    private GameFeelData feel;
    private float age;

    public void Show(string message, Color color, GameFeelData gameFeel)
    {
        feel = gameFeel;
        label.text = message;
        label.color = color;
        back.size = new Vector2(0.5f + 0.24f * message.Length, 0.65f);
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * (feel.messageRiseSpeed * Time.deltaTime);
        float alpha = Mathf.Clamp01(2f * (1f - age / feel.messageSeconds));
        label.color = WithAlpha(label.color, alpha);
        back.color = WithAlpha(back.color, alpha);
        if (age >= feel.messageSeconds) Destroy(gameObject);
    }

    private static Color WithAlpha(Color color, float alpha)
    {
        color.a = alpha;
        return color;
    }
}
