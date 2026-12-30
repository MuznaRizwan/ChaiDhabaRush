using System.Collections.Generic;
using UnityEngine;

/// <summary>Numbers shared by every level that decide how the game feels, not how hard it is.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Game Feel")]
public class GameFeelData : ScriptableObject
{
    // No starting values here on purpose: a forgotten number is reported instead of being guessed.
    [Header("Customers")]
    [Tooltip("How fast customers walk in and out, in units per second. The play area is 16 units wide.")]
    public float walkSpeed;
    [Tooltip("How long an angry customer shows it before getting up. The seat stays taken.")]
    public float reactSeconds;
    [Tooltip("The hop while eating or angry.")]
    public float reactHopHeight;

    [Header("Customer warnings")]
    [Tooltip("The mouth turns annoyed when the patience bar is below this part of full (0 to 1).")]
    [Range(0f, 1f)] public float annoyedFaceBelow;
    [Tooltip("The customer starts to tremble when the patience bar is below this part of full (0 to 1).")]
    [Range(0f, 1f)] public float trembleBelow;
    public float trembleSize;
    [Tooltip("The shake when you tap a customer without having their order.")]
    public float refuseShakeSeconds;
    public float refuseShakeSize;

    [Header("Stations")]
    [Tooltip("How much a finished item grows and shrinks. 0.1 is 10 percent.")]
    public float readyPulseSize;

    [Header("Messages and timer")]
    public float messageSeconds;
    public float messageRiseSpeed;
    public float rushBannerSeconds;
    [Tooltip("The timer changes colour when this many seconds are left.")]
    public float lowTimeSeconds;

    /// <summary>Everything that would break the game, in words. Empty when the data is fine.</summary>
    public IEnumerable<string> Problems()
    {
        if (walkSpeed <= 0f) yield return $"{name}: Walk Speed must be above 0.";
        if (reactSeconds <= 0f) yield return $"{name}: React Seconds must be above 0.";
        if (messageSeconds <= 0f) yield return $"{name}: Message Seconds must be above 0.";
        if (rushBannerSeconds <= 0f) yield return $"{name}: Rush Banner Seconds must be above 0.";
    }
}
