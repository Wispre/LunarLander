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
            Destinations.Occupy(passenger.Info.StartingLocation);
            destination.AddWaitingPassenger(passenger);
        }
    }

    private void SpawnPassenger(Destination arrivedAt, Passenger passenger)
    {
        /// I want to grab a location from a list and check its distance, if its not far enough then look for another location
        Destination targetSpawn = null;
        List<Destination> shrinkingList = new List<Destination>(Destinations.Vacant);

        while (targetSpawn == null && shrinkingList.Count > 0)
        {
            var testSpawnSpot = shrinkingList.GetRandomObjectAndShorterList(out shrinkingList);

            var passengerPos = passenger.gameObject.transform.position;
            var testSpawnPos = testSpawnSpot.transform.position;

            Debug.Log($"distance: {Vector3.Distance(passengerPos, testSpawnPos)}");

            if (Vector3.Distance(passengerPos, testSpawnPos) >= MinSpawnDistance)
            {
                targetSpawn = testSpawnSpot;
                passenger.gameObject.SetActive(true);
                passenger.transform.position = targetSpawn.SpawnPoint.position;
                Debug.Log($"Spawning at {targetSpawn.name}");
            }
        }
    }

}