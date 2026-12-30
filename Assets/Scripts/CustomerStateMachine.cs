using System;

public enum CustomerState { Arriving, Waiting, Eating, LeavingHappy, LeavingAngry }

/// <summary>
/// Decides which state a customer is in. It knows nothing about pictures, seats or money:
/// Customer listens to Changed and shows the result.
///
/// Arriving -> Waiting -> Eating -> LeavingHappy
///                     -> LeavingAngry
/// </summary>
public class CustomerStateMachine
{
    private readonly float patienceSeconds;
    private float patienceLeft;
    private float eatingLeft;

    /// <summary>Raised after every state change, with the new state.</summary>
    public event Action<CustomerState> Changed;

    public CustomerState State { get; private set; } = CustomerState.Arriving;

    /// <summary>1 is full patience, 0 is none left.</summary>
    public float PatienceFraction => Math.Max(0f, patienceLeft / patienceSeconds);

    public CustomerStateMachine(float patienceSeconds, float eatSeconds)
    {
        this.patienceSeconds = patienceLeft = patienceSeconds;
        eatingLeft = eatSeconds;
    }

    /// <summary>The customer has reached their seat.</summary>
    public void SitDown() => ChangeTo(CustomerState.Waiting);

    /// <summary>The customer has everything they ordered.</summary>
    public void StartEating() => ChangeTo(CustomerState.Eating);

    /// <summary>Lets time pass. Running out of patience or finishing the food changes the state.</summary>
    public void Tick(float seconds)
    {
        if (State == CustomerState.Waiting)
        {
            patienceLeft -= seconds;
            if (patienceLeft <= 0f) ChangeTo(CustomerState.LeavingAngry);
        }
        else if (State == CustomerState.Eating)
        {
            eatingLeft -= seconds;
            if (eatingLeft <= 0f) ChangeTo(CustomerState.LeavingHappy);
        }
    }

    /// <summary>The only place where the state changes.</summary>
    private void ChangeTo(CustomerState next)
    {
        if (!IsAllowed(State, next)) throw new InvalidOperationException($"A customer cannot go from {State} to {next}.");
        State = next;
        Changed?.Invoke(next);
    }

    private static bool IsAllowed(CustomerState from, CustomerState to) => (from, to) switch
    {
        (CustomerState.Arriving, CustomerState.Waiting) => true,
        (CustomerState.Waiting, CustomerState.Eating) => true,
        (CustomerState.Waiting, CustomerState.LeavingAngry) => true,
        (CustomerState.Eating, CustomerState.LeavingHappy) => true,
        _ => false
    };
}
