using System.Collections.Generic;
using UnityEngine;


public class PassengerGenerator : MonoBehaviour
{
    public List<PassengerVisuals> Visuals;
    public List<Destination> Destinations;
    public List<TipTrait> TipTraits;

    [Space(5)]
    [Min(0)]
    public int TipPerUnit;

    public Passenger Generate(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = Destinations.GetRandom();
        TipTrait trait = TipTraits.GetRandom();
        float fare = GenerateFare(Spawn, destination);

        return new Passenger(visual, destination, trait, fare);
    }

    private float GenerateFare(Destination Start, Destination End)
    {
        var fare = GetDestinationDistance(Start, End) * TipPerUnit;
        return fare;
    }

    private float GetDestinationDistance(Destination Start, Destination End)
    {
        //use nav mesh to grab distance
        return 0f;
    }
}