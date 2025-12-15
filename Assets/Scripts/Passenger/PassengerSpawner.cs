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
        for(int i = 0; i < Destinations.PickupLocations.Count; i++)
        {
            var destination = Destinations.PickupLocations[i];
            var passenger = Instantiate(PassengerPrefab, destination.SpawnPoint.position, Quaternion.identity);
            /*var passData = PassGenerator.GenerateData(destination);
            passenger.AddData(passData);*/
            GivePassengerData(destination, passenger);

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
        List<Destination> shrinkingList = new List<Destination>(Destinations.PickupLocations);

        shrinkingList.Remove(arrivedAt);

        string thing = string.Empty;

        foreach (Destination dest in shrinkingList)
        {
            thing += " " + dest.DestinationName;
        }
        Debug.Log($"arrived at: {arrivedAt.DestinationName}     choosing between: {thing}");

        while (targetSpawn == null && shrinkingList.Count > 0)
        {
            var testSpawnSpot = shrinkingList.GetRandomObjectAndShorterList(out shrinkingList);
            var passengerPos = passenger.gameObject.transform.position;
            var testSpawnPos = testSpawnSpot.transform.position;

            if (Vector3.Distance(passengerPos, testSpawnPos) >= MinSpawnDistance && testSpawnSpot.WaitingPassenger == null)
            {
                SpawnInFarVacantLocation(testSpawnSpot, targetSpawn, passenger);
                targetSpawn = testSpawnSpot;

                GivePassengerData(targetSpawn, passenger);
            }
        }
    }

    private void SpawnInFarVacantLocation(Destination testSpawnSpot, Destination targetSpawn, Passenger passenger)
    {
        targetSpawn = testSpawnSpot;
        passenger.gameObject.SetActive(true);
        passenger.transform.position = targetSpawn.SpawnPoint.position;
        if (Destinations.DestinationIsVacant(targetSpawn))
        {
            Destinations.Occupy(targetSpawn, passenger);
        }
    }

    private void GivePassengerData(Destination current, Passenger passenger)
    {
        var passData = PassGenerator.GenerateData(current);
        passenger.AddData(passData);
    }
}