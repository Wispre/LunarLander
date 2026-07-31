using System.Collections.Generic;
using UnityEngine;

public class PassengerSpawner : MonoBehaviour
{
    //public PassengerGenerator PassGenerator;
    public DestinationsHolder Destinations;
    [Space(5)]
    public Passenger PassengerPrefab;
    [Min(0)]
    public float MinSpawnDistance;

    public List<PassengerVisuals> Visuals = new();
    public TraitManager TipTraitsManager;
    [Header("Landing Spots")]
    public DestinationsHolder destinationHolder;
    [Space(10)]
    public FareCalculator Calculator;
    [Min(0)]
    public int TipPerUnit;

    private List<Destination> destinationsListCopy;
    private List<Passenger> passengers = new();

    public PassengerData GenerateData(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetTargetDestination(Spawn);
        ITipTrait trait = TipTraitsManager.GetRandomTrait();
        float fare = GenerateFare(Spawn, destination);

        return new PassengerData(visual, destination, Spawn, trait, fare);
    }
    private void Awake()
    {
        destinationsListCopy = new List<Destination>(destinationHolder.PickupLocations);
    }

    private void Start()
    {
        for (int i = 0; i < Destinations.PickupLocations.Count; i++)
        {
            var destination = Destinations.PickupLocations[i];
            var passenger = Instantiate(PassengerPrefab, destination.SpawnPoint.position, Quaternion.identity);

            GivePassengerData(destination, passenger);
            Debug.Log($"passenger exists {passenger != null}   has icon {passenger.TraitImage != null}");
            SetupIcons(passenger);

            passengers.Add(passenger);
            if (Destinations.DestinationIsVacant(destination))
            {
                Destinations.Occupy(destination, passenger);
            }
        }
    }
    private void OnEnable()
    {
        Passenger.OnCompletedArrival += SpawnPassenger;
    }

    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= SpawnPassenger;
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

    private void SpawnPassenger(Destination arrivedAt, Passenger passenger)
    {
        Destination targetSpawn = null;
        List<Destination> shrinkingList = new List<Destination>(Destinations.PickupLocations);

        shrinkingList.Remove(arrivedAt);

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
                SetupIcons(passenger);
            }
        }
    }

    private void SetupIcons(Passenger passenger)
    {
        passenger.TraitImage.sprite = passenger.Info.Trait.GetIcon();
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
        var passData = GenerateData(current);
        passenger.AddData(passData, current);
    }
}