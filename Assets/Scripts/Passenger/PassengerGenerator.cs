using System.Collections.Generic;
using UnityEngine;


public class PassengerGenerator : MonoBehaviour
{
    public List<PassengerVisuals> Visuals;
    public List<Destination> Destinations;
    public List<TipTrait> TipTraits;

    public Passenger Generate()
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = Destinations.GetRandom();
        TipTrait trait = TipTraits.GetRandom();

        return new Passenger(visual, destination, trait);
    }
}
