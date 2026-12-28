using UnityEngine;

/// <summary>Keeps the whole 16:9 play area on screen, whatever shape the window is.</summary>
[RequireComponent(typeof(Camera))]
public class FitCamera : MonoBehaviour
{
    private const float HalfHeight = 4.5f;
    private const float DesignAspect = 16f / 9f;

    private Camera cam;

    private void Awake() => cam = GetComponent<Camera>();

    private void Update()
    {
        cam.orthographicSize = HalfHeight * Mathf.Max(1f, DesignAspect / cam.aspect);
    }
}
