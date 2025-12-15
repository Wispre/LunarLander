using System.Collections.Generic;
using UnityEngine;


public class PassengerGenerator : MonoBehaviour
{
    public List<PassengerVisuals> Visuals = new();
    public TraitManager TipTraitsManager;
    [Header("Landing Spots")]
    public DestinationsHolder destinationHolder;
    [Space(10)]
    public FareCalculator Calculator;

    [Min(0)]
    public int TipPerUnit;

    private List<Destination> destinationsListCopy;

    private void Awake()
    {
        destinationsListCopy = new List<Destination>(destinationHolder.PickupLocations);
    }

    public PassengerData GenerateData(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetTargetDestination(Spawn);
        ITipTrait trait = TipTraitsManager.GetRandomTrait();
        float fare = GenerateFare(Spawn, destination);

        return new PassengerData(visual, destination, Spawn, trait, fare);
    }

    private Destination GetTargetDestination(Destination from)
    {
        if (destinationsListCopy.Count == 0 || from == null) return null;

        Destination goTo;

        if (destinationsListCopy.Contains(from))
        {
            destinationsListCopy.Remove(from);
            goTo = destinationsListCopy.GetRandom();
            destinationsListCopy.Add(from);
        }
        else
        {
            goTo = destinationsListCopy.GetRandom();
        }

            return goTo;
    }

    private float GenerateFare(Destination Start, Destination End)
    {
        var fare = Calculator.GenerateFare(Start.GetCoordinates(), End.GetCoordinates(), TipPerUnit);
        return fare;
    }
}