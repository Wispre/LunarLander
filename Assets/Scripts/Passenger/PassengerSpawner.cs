using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.FilePathAttribute;

public class PassengerSpawner : MonoBehaviour
{
    public PassengerGenerator PassGenerator;
    public DestinationsHolder Destinations;
    [Space(5)]
    public Passenger PassengerPrefab;

    private List<Passenger> passengers = new();

    private void Start()
    {
        for(int i = 0; i < Destinations.Locations.Count; i++)
        {
            var destination = Destinations.Locations[i];
            var passenger = Instantiate(PassengerPrefab, destination.SpawnPoint.position, Quaternion.identity);
            var passData = PassGenerator.GenerateData(destination);
            passenger.AddData(passData);

            passengers.Add(passenger);
        }
    }


}
