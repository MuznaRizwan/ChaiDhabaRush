using System.Collections.Generic;
using UnityEngine;

/// <summary>One kind of customer. Add an asset in Assets/Data/Customers to make a new kind.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Customer Type")]
public class CustomerTypeData : ScriptableObject
{
    // No starting values here on purpose: a forgotten number is reported instead of being guessed.
    public string displayName;
    public Color shirtColor;

    [Tooltip("Multiplies the level's patience. 1 waits the normal time, 0.7 is impatient, 1.5 is relaxed.")]
    public float patienceMultiplier;
    [Tooltip("How many items this customer orders at once.")]
    public int orderSize;
    [Tooltip("Multiplies the level's biggest tip. 0 never tips.")]
    public float tipMultiplier;
    [Tooltip("How long they eat before leaving. The seat stays taken.")]
    public float eatSeconds;

    /// <summary>Everything that would break this customer, in words. Empty when the data is fine.</summary>
    public IEnumerable<string> Problems()
    {
        if (string.IsNullOrEmpty(displayName)) yield return $"{name}: Display Name is empty.";
        if (shirtColor.a <= 0f) yield return $"{name}: Shirt Color is invisible.";
        if (patienceMultiplier <= 0f) yield return $"{name}: Patience Multiplier must be above 0.";
        if (orderSize <= 0) yield return $"{name}: Order Size must be above 0.";
        if (tipMultiplier < 0f) yield return $"{name}: Tip Multiplier cannot be below 0.";
        if (eatSeconds <= 0f) yield return $"{name}: Eat Seconds must be above 0.";
    }
}
