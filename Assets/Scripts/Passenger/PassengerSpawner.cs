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

    public void MoveToInRocket(Passenger passenger)
    {
        passenger.transform.parent = passengerInRocket.transform;
    }

    private void Awake()
    {
        destinationsListCopy = new List<Destination>(destinationHolder.PickupLocations);
    }

    private void Start()
    {
        SpawnPassengersEverywhere();
        SaveCurrentPassengers();
    }

    private void OnEnable()
    {
        Passenger.OnCompletedArrival += SpawnPassengerOffScreen;
        Passenger.OnEjectStarted += SpawnEjectingReplacement;
        Passenger.OnEjectFinished += UnusePassenger;
        Passenger.OnBeginEnteringShip += MoveToInRocket;
        gameStateManager.OnGameStateUpdateLate += SpawnOnTimerStart;
    }

    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= SpawnPassengerOffScreen;
        Passenger.OnEjectStarted -= SpawnEjectingReplacement;
        Passenger.OnEjectFinished -= UnusePassenger;
        gameStateManager.OnGameStateUpdateLate -= SpawnOnTimerStart;
    }

    private void SpawnPassengerOffScreen(Passenger passenger, Destination destination = null)
    {
        Destination SpawnSpot = null;
        List<Destination> shrinkingList = new List<Destination>(Destinations.PickupLocations);

        while (SpawnSpot == null && shrinkingList.Count > 0)
        {
            var spot = Random.Range(0, shrinkingList.Count);
            var testSpot = shrinkingList[spot];
            var passengerPos = passenger.gameObject.transform.position;
            var testSpawnPos = testSpot.transform.position;
            var isDestinationFarEnough = (Vector3.Distance(passengerPos, testSpawnPos) >= MinSpawnDistance);

            if (isDestinationFarEnough && testSpot.WaitingPassenger == null)
            {
                if(SpawnInVacantLocation(testSpot, passenger))
                {
                    SpawnSpot = testSpot;
                    passengers.Add(passenger);
                }
            }
            else
            {
                shrinkingList.RemoveAt(spot);
            }
        }
    }

    private void SpawnPassengersEverywhere()
    {
        for(int i = 0; i < Destinations.PickupLocations.Count; i++)
        {
            SpawnPassengerOffScreen(SpawnDatalessPassenger());
        }
    }

    private PassengerData GenerateData(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetTargetDestination(Spawn);
        ITipTrait trait = TipTraitsManager.GetRandomTrait();
        int fare = GenerateFare(Spawn, destination);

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

            pass.AddData(savedPassengers[i]);
            pass.gameObject.SetActive(true);
            pass.transform.parent = passengersInUse.transform;
            pass.transform.position = savedPassengers[i].StartingLocation.SpawnPoint.position;
            pass.transform.rotation = Quaternion.identity;

            Destinations.Occupy(pass, savedPassengers[i].StartingLocation);
        }
    }

    private void SpawnOnTimerStart()
    {
        if (gameStateManager.currentGameState == GameState.Timer)
        {
            ClearPassengers();
            SpawnPassengersEverywhere();
        }
        else if (gameStateManager.currentGameState == GameState.Casual)
        {
            ClearPassengers();
            SpawnSavedPassengers();
        }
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
        replacement.gameObject.transform.position = ejectedPassenger.Info.StartingLocation.transform.position;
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

    private void UnusePassenger(Passenger passenger)
    {
        passenger.transform.parent = passengersUnused.transform;
    }

    private bool SpawnInVacantLocation(Destination testSpawnSpot, Passenger passenger)
    {
        if (!Destinations.DestinationIsVacant(testSpawnSpot)) return false;

        passenger.gameObject.SetActive(true);
        passenger.transform.position = testSpawnSpot.SpawnPoint.position;
        GivePassengerData(testSpawnSpot, passenger);

        Destinations.Occupy(passenger, testSpawnSpot);
        testSpawnSpot.AddWaitingPassenger(passenger);
        return true;

    }
    private void GivePassengerData(Destination current, Passenger passenger)
    {
        var passData = GenerateData(current);
        passenger.AddData(passData);
    }
}