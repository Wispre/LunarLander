using System.Collections.Generic;
using UnityEngine;

public class PassengerSpawner : MonoBehaviour
{
    public PassengerGenerator PassGenerator;
    public DestinationsHolder Destinations;
    [Space(5)]
    public Passenger PassengerPrefab;

    private List<Passenger> passengers = new();

    private void OnEnable()
    {
        Passenger.OnCompletedArrival += SpawnPassenger;
    }

    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= SpawnPassenger;
    }

    private void Start()
    {
        for(int i = 0; i < Destinations.Locations.Count; i++)
        {
            var destination = Destinations.Locations[i];
            var passenger = Instantiate(PassengerPrefab, destination.SpawnPoint.position, Quaternion.identity);
            var passData = PassGenerator.GenerateData(destination);
            passenger.AddData(passData);

            passengers.Add(passenger);
            Destinations.Occupy(passenger.Info.StartingLocation);
            destination.AddWaitingPassenger(passenger);
        }
    }

    private void SpawnPassenger(Destination arrivedAt)
    {
        var destination = Destinations.Locations.GetRandomExcluding(arrivedAt);


    }

}
