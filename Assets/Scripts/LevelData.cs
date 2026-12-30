using System.Collections.Generic;
using UnityEngine;

/// <summary>All the numbers that decide how hard a level is.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Level")]
public class LevelData : ScriptableObject
{
    // No starting values here on purpose: a forgotten number is reported instead of being guessed.
    [Header("Win and lose")]
    public float durationSeconds;
    public int moneyTarget;
    public int maxAnnoyed;

    [Header("Customers")]
    public MenuItemData[] menu;
    public float patienceSeconds;
    [Tooltip("How long after the start the first customer walks in.")]
    public float firstCustomerSeconds;
    public float secondsBetweenCustomers;
    [Tooltip("No new customers arrive in the last few seconds, so nobody sits down too late to be served.")]
    public float lastArrivalSeconds;

    [Header("Rush")]
    [Tooltip("The rush begins when this many seconds are left.")]
    public float rushStartsAt;
    public float rushPatienceSeconds;
    public float rushSecondsBetweenCustomers;

    [Header("Tips")]
    [Tooltip("Tip for serving at full patience. It shrinks with the patience bar.")]
    public int maxTip;

    /// <summary>Everything that would break the level, in words. Empty when the data is fine.</summary>
    public IEnumerable<string> Problems()
    {
        if (durationSeconds <= 0f) yield return $"{name}: Duration Seconds must be above 0.";
        if (moneyTarget <= 0) yield return $"{name}: Money Target must be above 0.";
        if (maxAnnoyed <= 0) yield return $"{name}: Max Annoyed must be above 0.";
        if (patienceSeconds <= 0f) yield return $"{name}: Patience Seconds must be above 0.";
        if (secondsBetweenCustomers <= 0f) yield return $"{name}: Seconds Between Customers must be above 0.";
        if (rushStartsAt > 0f && rushPatienceSeconds <= 0f) yield return $"{name}: Rush Patience Seconds must be above 0.";
        if (rushStartsAt > 0f && rushSecondsBetweenCustomers <= 0f) yield return $"{name}: Rush Seconds Between Customers must be above 0.";

        if (menu == null || menu.Length == 0)
        {
            yield return $"{name}: the Menu is empty.";
            yield break;
        }
        foreach (MenuItemData item in menu)
        {
            if (item == null) yield return $"{name}: the Menu has an empty row.";
            else foreach (string problem in item.Problems()) yield return problem;
        }
    }
}
