using UnityEngine;

/// <summary>All the numbers that decide how hard a level is.</summary>
[CreateAssetMenu(menuName = "Chai Dhaba Rush/Level")]
public class LevelData : ScriptableObject
{
    [Header("Win and lose")]
    public float durationSeconds = 90f;
    public int moneyTarget = 600;
    public int maxAnnoyed = 3;

    [Header("Customers")]
    public MenuItemData[] menu;
    public float patienceSeconds = 16f;
    public float secondsBetweenCustomers = 3.8f;
    [Tooltip("No new customers arrive in the last few seconds, so nobody sits down too late to be served.")]
    public float lastArrivalSeconds = 6f;

    [Header("Rush")]
    [Tooltip("The rush begins when this many seconds are left.")]
    public float rushStartsAt = 35f;
    public float rushPatienceSeconds = 12f;
    public float rushSecondsBetweenCustomers = 2.2f;

    [Header("Tips")]
    [Tooltip("Tip for serving at full patience. It shrinks with the patience bar.")]
    public int maxTip = 10;
}
