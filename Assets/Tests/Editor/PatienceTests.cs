using System;
using NUnit.Framework;

/// <summary>How patience runs down, and what it does to the customer's state.</summary>
public class PatienceTests
{
    [Test]
    public void PatienceRunsDownOnlyWhileWaiting()
    {
        var customer = new CustomerStateMachine(patienceSeconds: 10f, eatSeconds: 2f);

        customer.Tick(4f); // Still walking to the seat.
        Assert.AreEqual(1f, customer.PatienceFraction, 0.001f);

        customer.SitDown();
        customer.Tick(4f);
        Assert.AreEqual(0.6f, customer.PatienceFraction, 0.001f);

        customer.StartEating();
        customer.Tick(1f);
        Assert.AreEqual(0.6f, customer.PatienceFraction, 0.001f);
    }

    [Test]
    public void CustomerLeavesAngryWhenPatienceRunsOut()
    {
        var customer = new CustomerStateMachine(patienceSeconds: 10f, eatSeconds: 2f);
        customer.SitDown();

        customer.Tick(9f);
        Assert.AreEqual(CustomerState.Waiting, customer.State);

        customer.Tick(1f);
        Assert.AreEqual(CustomerState.LeavingAngry, customer.State);
        Assert.AreEqual(0f, customer.PatienceFraction);
    }

    [Test]
    public void ServedCustomerEatsThenLeavesHappy()
    {
        var customer = new CustomerStateMachine(patienceSeconds: 10f, eatSeconds: 2f);
        customer.SitDown();
        customer.StartEating();

        customer.Tick(1f);
        Assert.AreEqual(CustomerState.Eating, customer.State);

        customer.Tick(1f);
        Assert.AreEqual(CustomerState.LeavingHappy, customer.State);
    }

    [Test]
    public void AngryCustomerCannotBeServed()
    {
        var customer = new CustomerStateMachine(patienceSeconds: 10f, eatSeconds: 2f);
        customer.SitDown();
        customer.Tick(10f);

        Assert.Throws<InvalidOperationException>(() => customer.StartEating());
        Assert.AreEqual(CustomerState.LeavingAngry, customer.State);
    }
}
