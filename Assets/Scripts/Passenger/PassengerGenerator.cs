using System.Collections.Generic;
using UnityEngine;


public class PassengerGenerator : MonoBehaviour
{
    public List<PassengerVisuals> Visuals = new();
    public List<TipTrait> TipTraits = new();
    [Header("Landing Spots")]
    public DestinationsHolder destinationHolder;
    [Space(5)]
    public FareCalculator Calculator;

    [Space(5)]
    [Min(0)]
    public int TipPerUnit;

    private void Start()
    {
        var destination1 = destinationHolder.Locations.GetRandom();
        var one = Generate(destination1);
        Debug.Log($"Hello. I am here at {destination1.DestinationName}, but I want to be at {one.ArriveAt.DestinationName}. I will pay you {one.Fare}");
    }

    public PassengerData Generate(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetTargetDestination(Spawn);
        TipTrait trait = TipTraits.GetRandom();
        float fare = GenerateFare(Spawn, destination);

        return new PassengerData(visual, destination, trait, fare);
    }

    private Destination GetTargetDestination(Destination from)
    {
        if (destinationHolder.Locations.Count == 0 || from == null) return null;

        Destination goTo;

        if (destinationHolder.Locations.Contains(from))
        {
            destinationHolder.Locations.Remove(from);
            goTo = destinationHolder.Locations.GetRandom();
            destinationHolder.Locations.Add(from);
        }
        else
        {
            goTo = destinationHolder.Locations.GetRandom();
        }

            return goTo;
    }

    private float GenerateFare(Destination Start, Destination End)
    {
        var fare = Calculator.GenerateFare(Start.GetCoordinates(), End.GetCoordinates(), TipPerUnit);
        return fare;
    }
}