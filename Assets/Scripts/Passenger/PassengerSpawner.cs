using System.Collections.Generic;
using UnityEngine;

public class PassengerSpawner : MonoBehaviour
{
    public PassengerGenerator PassGenerator;
    public DestinationsHolder Destinations;
    [Space(5)]
    public Passenger PassengerPrefab;
    [Min(0)]
    public float MinSpawnDistance;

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
            if (Destinations.DestinationIsVacant(destination))
            {
                Destinations.Occupy(destination, passenger);
            }
        }
    }

    private void SpawnPassenger(Destination arrivedAt, Passenger passenger)
    {
        Destination targetSpawn = null;
        List<Destination> shrinkingList = new List<Destination>(Destinations.Vacant);
        shrinkingList.Remove(arrivedAt);

        while (targetSpawn == null && shrinkingList.Count > 0)
        {
            var testSpawnSpot = shrinkingList.GetRandomObjectAndShorterList(out shrinkingList);

            var passengerPos = passenger.gameObject.transform.position;
            var testSpawnPos = testSpawnSpot.transform.position;

            if (Vector3.Distance(passengerPos, testSpawnPos) >= MinSpawnDistance && testSpawnSpot.WaitingPassenger == null)
            {
                targetSpawn = testSpawnSpot;
                passenger.gameObject.SetActive(true);
                passenger.transform.position = targetSpawn.SpawnPoint.position;
                if (Destinations.DestinationIsVacant(targetSpawn))
                {
                    Destinations.Occupy(targetSpawn, passenger);
                }
            }
        }
    }

}