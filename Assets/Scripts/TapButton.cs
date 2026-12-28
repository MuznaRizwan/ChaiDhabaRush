using UnityEngine;
using UnityEngine.Events;

/// <summary>A simple button for the start and result screens.</summary>
public class TapButton : MonoBehaviour, ITappable
{
    [SerializeField] private UnityEvent tapped;

    public void OnTap() => tapped.Invoke();
}
