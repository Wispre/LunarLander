using System.Collections.Generic;
using UnityEngine;

public class PassengerSpawner : MonoBehaviour
{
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

    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private int timerModeBonusMultiplier;
    [Header("Passengers")]
    [SerializeField] private GameObject passengersInUse;
    [SerializeField] private GameObject passengersUnused;
    [SerializeField] private GameObject passengerInRocket;

    private List<Destination> destinationsListCopy;
    private List<Passenger> passengers = new();

    private List<PassengerData> savedPassengers = new();

    public void ParentToRocketPool(Passenger passenger)
    {
        passenger.transform.parent = passengerInRocket.transform;
    }

    private void Awake()
    {
        destinationsListCopy = new List<Destination>(destinationHolder.PickupLocations);
    }

    private void Start()
    {
        SpawnPassengers();
        SaveCurrentPassengers();
    }

    private PassengerData GenerateData(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetTargetDestination(Spawn);
        ITipTrait trait = TipTraitsManager.GetRandomTrait();
        int fare = GenerateFare(Spawn, destination);

/*        if (gameStateManager.currentGameState == GameState.Timer)
        {
            Debug.Log($"before: {fare}");
            fare *= timerModeBonusMultiplier;
            Debug.Log($"after: {fare}");
        }*/

        return new PassengerData(visual, destination, Spawn, trait, fare);
    }

    private Passenger SpawnDatalessPassenger()
    {
        Passenger pass;

        if(passengersUnused.transform.childCount > 0)
        {
            pass = passengersUnused.transform.GetChild(0).GetComponent<Passenger>();
        }
        else
        {
            pass = Instantiate(PassengerPrefab, Vector3.zero, Quaternion.identity);
        }

        pass.transform.parent = passengersInUse.transform;
        pass.gameObject.SetActive(true);
        pass.ClearData();

        return pass;
    }

    private void ClearPassengers()
    {
        for (int i = passengersInUse.transform.childCount - 1; i >= 0; i--)
        {
            var passObj = passengersInUse.transform.GetChild(i).gameObject;
            passObj.transform.parent = passengersUnused.transform;
            passObj.SetActive(false);
        }

        destinationHolder.UnoccupyAll();
    }

    private void SpawnSavedPassengers()
    {
        if (savedPassengers.Count == 0) return;

        for (int i = 0; i < savedPassengers.Count; i++)
        {
            var pass = passengersUnused.transform.GetChild(0).GetComponent<Passenger>();
            pass.gameObject.name = i.ToString();

            pass.AddData(savedPassengers[i], savedPassengers[i].StartingLocation, this);
            pass.gameObject.SetActive(true);
            pass.transform.parent = passengersInUse.transform;
            pass.transform.position = savedPassengers[i].StartingLocation.SpawnPoint.position;
            pass.transform.rotation = Quaternion.identity;

            Destinations.Occupy(pass, savedPassengers[i].StartingLocation);
            SetupIcons(pass);
        }
    }

    private void SpawnPassengers()
    {
        for (int i = 0; i < Destinations.PickupLocations.Count; i++)
        {
            var destination = Destinations.PickupLocations[i];
            var passenger = SpawnDatalessPassenger();
            passenger.transform.position = destination.SpawnPoint.position;

            GivePassengerData(destination, passenger);
            SetupIcons(passenger);

            passengers.Add(passenger);
            if (Destinations.DestinationIsVacant(destination))
            {
                Destinations.Occupy(passenger, destination);
            }
        }
    }

    private void SpawnOnTimerStart()
    {
        if (gameStateManager.currentGameState == GameState.Timer)
        {
            ClearPassengers();
            SpawnPassengers();
        }
        else if (gameStateManager.currentGameState == GameState.Casual)
        {
            ClearPassengers();
            SpawnSavedPassengers();
        }
    }

    private void OnEnable()
    {
        Passenger.OnCompletedArrival += SpawnPassenger;
        Passenger.OnEjectStarted += SpawnEjectingReplacement;
        Passenger.OnEjectFinished += Unusepassenger;
        Passenger.OnBeginEnteringShip += ParentToRocketPool;
        gameStateManager.OnGameStateUpdateLate += SpawnOnTimerStart;
    }

    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= SpawnPassenger;
        Passenger.OnEjectStarted -= SpawnEjectingReplacement;
        Passenger.OnEjectFinished -= Unusepassenger;
        gameStateManager.OnGameStateUpdateLate -= SpawnOnTimerStart;
    }

    private void SaveCurrentPassengers()
    {
        savedPassengers.Clear();
        foreach (Passenger passenger in passengersInUse.transform.GetComponentsInChildren<Passenger>())
        {
            savedPassengers.Add(passenger.Info);
        }
    }

    private void SpawnEjectingReplacement(Passenger ejectedPassenger)
    {
        var replacement = SpawnDatalessPassenger();
        replacement.gameObject.transform.position = ejectedPassenger.SpawnedLocation.transform.position;
        replacement.transform.parent = passengersInUse.transform;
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

    private int GenerateFare(Destination Start, Destination End)
    {
        var fare = (int)Calculator.GenerateFare(Start.GetCoordinates(), End.GetCoordinates());

        if(gameStateManager.currentGameState == GameState.Timer)
        {
            fare *= timerModeBonusMultiplier;
        }

        return fare;
    }

    private void SpawnPassenger(Passenger passenger,  Destination destination)
    {
        Destination targetSpawn = null;
        List<Destination> shrinkingList = new List<Destination>(Destinations.PickupLocations);

        if (destination == null)
        {
            shrinkingList.Remove(passenger.Info.ArriveAt);
        }
        else
        {
            shrinkingList.Remove(destination);
        }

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

    private void Unusepassenger(Passenger passenger)
    {
        passenger.transform.parent = passengersUnused.transform;
    }

    private void SetupIcons(Passenger passenger)
    {
        passenger.TraitImage.sprite = passenger.Info.Trait.GetIcon();
        passenger.DestinationImage.sprite = passenger.Info.ArriveAt.GetIcon();
    }

    private void SpawnInFarVacantLocation(Destination testSpawnSpot, Destination targetSpawn, Passenger passenger)
    {
        targetSpawn = testSpawnSpot;
        passenger.gameObject.SetActive(true);
        passenger.transform.position = targetSpawn.SpawnPoint.position;
        if (Destinations.DestinationIsVacant(targetSpawn))
        {
            Destinations.Occupy(passenger, targetSpawn);
        }
    }
    private void GivePassengerData(Destination current, Passenger passenger)
    {
        var passData = GenerateData(current);
        passenger.AddData(passData, current, this);
    }
}