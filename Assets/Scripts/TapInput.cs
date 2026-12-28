using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Turns a mouse click or a finger touch into the same OnTap call.</summary>
public class TapInput : MonoBehaviour
{
    // Some devices also report a touch as a mouse click. Ignore the mouse just after a touch.
    private const float MouseIgnoredAfterTouch = 0.5f;

    [SerializeField] private Camera gameCamera;

    private float lastTouchTime = -10f;

    private void Update()
    {
        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.isPressed) lastTouchTime = Time.time;
                if (touch.press.wasPressedThisFrame) Tap(touch.position.ReadValue());
            }
        }

        bool touchWasRecent = Time.time - lastTouchTime < MouseIgnoredAfterTouch;
        if (!touchWasRecent && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Tap(Mouse.current.position.ReadValue());
        }
    }

    private void Tap(Vector2 screenPosition)
    {
        // When colliders overlap, OverlapPoint returns the one nearest the camera, so panels win.
        Vector2 worldPosition = gameCamera.ScreenToWorldPoint(screenPosition);
        Collider2D hit = Physics2D.OverlapPoint(worldPosition);
        if (hit != null && hit.TryGetComponent(out ITappable tappable)) tappable.OnTap();
    }
}
