using System.Collections.Generic;
using UnityEngine;


public class PassengerGenerator : MonoBehaviour
{
    public List<PassengerVisuals> Visuals = new();
    public List<TipTrait> TipTraits = new();
    [Header("Landing Spots")]
    public Destination Home;
    public List<Destination> Destinations = new();
    [Space(5)]
    public FareCalculator Calculator;

    [Space(5)]
    [Min(0)]
    public int TipPerUnit;

    private void Start()
    {
        var destination1 = Destinations.GetRandom();
        var one = Generate(destination1);
        Debug.Log($"Hello. I am here at {destination1.DestinationName}, but I want to be at {one.ArriveAt.DestinationName}. I will pay you {one.Fare}");
    }

    public Passenger Generate(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetTargetDestination(Spawn);
        TipTrait trait = TipTraits.GetRandom();
        float fare = GenerateFare(Spawn, destination);

        return new Passenger(visual, destination, trait, fare);
    }

    private Destination GetTargetDestination(Destination from)
    {
        if (Destinations.Count == 0 || from == null) return null;

        Destination goTo;

        if (Destinations.Contains(from))
        {
            Destinations.Remove(from);
            goTo = Destinations.GetRandom();
            Destinations.Add(from);
        }
        else
        {
            goTo = Destinations.GetRandom();
        }

            return goTo;
    }

    private float GenerateFare(Destination Start, Destination End)
    {
        var fare = Calculator.GenerateFare(Start.GetCoordinates(), End.GetCoordinates(), TipPerUnit);
        return fare;
    }
}