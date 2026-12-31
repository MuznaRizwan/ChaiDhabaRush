using NUnit.Framework;
using UnityEngine;

/// <summary>What a customer pays: the price of the food, plus a tip that shrinks with their patience.</summary>
public class ScoringTests
{
    [Test]
    public void TipIsBiggestAtFullPatience()
    {
        Assert.AreEqual(10, Scoring.Tip(maxTip: 10, tipMultiplier: 1f, patienceFraction: 1f));
    }

    [Test]
    public void TipShrinksToNothingAsPatienceRunsOut()
    {
        Assert.AreEqual(5, Scoring.Tip(maxTip: 10, tipMultiplier: 1f, patienceFraction: 0.5f));
        Assert.AreEqual(0, Scoring.Tip(maxTip: 10, tipMultiplier: 1f, patienceFraction: 0f));
    }

    [Test]
    public void CustomerTypeMultipliesTheTip()
    {
        Assert.AreEqual(30, Scoring.Tip(maxTip: 10, tipMultiplier: 3f, patienceFraction: 1f));
        Assert.AreEqual(0, Scoring.Tip(maxTip: 10, tipMultiplier: 0f, patienceFraction: 1f));
    }

    [Test]
    public void PayAddsUpEveryItemAndTheTip()
    {
        var cheap = ScriptableObject.CreateInstance<MenuItemData>();
        var expensive = ScriptableObject.CreateInstance<MenuItemData>();
        cheap.price = 20;
        expensive.price = 45;

        Assert.AreEqual(72, Scoring.Pay(new[] { cheap, expensive }, tip: 7));

        Object.DestroyImmediate(cheap);
        Object.DestroyImmediate(expensive);
    }
}
