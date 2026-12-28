using UnityEngine;

/// <summary>A short message that floats up, fades and removes itself.</summary>
public class FloatingText : MonoBehaviour
{
    private const float Lifetime = 1.1f;
    private const float RiseSpeed = 0.9f;

    [SerializeField] private TextMesh label;
    [SerializeField] private SpriteRenderer back;

    private float age;

    public void Show(string message, Color color)
    {
        label.text = message;
        label.color = color;
        back.size = new Vector2(0.5f + 0.24f * message.Length, 0.65f);
    }

    private void Update()
    {
        age += Time.deltaTime;
        transform.position += Vector3.up * (RiseSpeed * Time.deltaTime);
        float alpha = Mathf.Clamp01(2f * (1f - age / Lifetime));
        label.color = WithAlpha(label.color, alpha);
        back.color = WithAlpha(back.color, alpha);
        if (age >= Lifetime) Destroy(gameObject);
    }

    private static Color WithAlpha(Color color, float alpha)
    {
        color.a = alpha;
        return color;
    }
}
