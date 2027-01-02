using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PassengerSpawner : MonoBehaviour
{
    [Header("Passenger")]
    [Space(5)]
    public Passenger PassengerPrefab;
    [Min(0)]
    public float MinDistanceApart;
    public TraitManager TipTraitsManager;
    public FareCalculator Calculator;
    public List<PassengerVisuals> Visuals = new();

    public DestinationsHolder LandingSpotsHolder;

    [Space(10)]
    [SerializeField] private GameStateManager gameStateManager;
    [SerializeField] private int timerModeBonusMultiplier;

    [Header("Passenger Pool")]
    [SerializeField] private GameObject passengersInUse;
    [SerializeField] private GameObject passengersUnused;
    [SerializeField] private GameObject passengerInRocket;

    private List<PassengerData> savedPassengers = new();

    public void MoveToInRocket(Passenger passenger)
    {
        passenger.transform.parent = passengerInRocket.transform;
    }
    public void MoveToUnusePassenger(Passenger passenger)
    {
        passenger.transform.parent = passengersUnused.transform;
    }
    public void MoveToUsePassenger(Passenger passenger)
    {
        passenger.transform.parent = passengersInUse.transform;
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
        Passenger.OnPassengerEnterShip += RemovePassengerFromTargetLocation;
        gameStateManager.OnGameStateUpdateLate += SpawnOnTimerStart;
    }

    private void OnDisable()
    {
        Passenger.OnCompletedArrival -= SpawnPassengerOffScreen;
        Passenger.OnEjectStarted -= SpawnEjectingReplacement;
        Passenger.OnEjectFinished -= UnusePassenger;
        Passenger.OnBeginEnteringShip -= MoveToInRocket;
        Passenger.OnPassengerEnterShip -= RemovePassengerFromTargetLocation;
        gameStateManager.OnGameStateUpdateLate -= SpawnOnTimerStart;
    }

    private void SpawnPassengersEverywhere()
    {
        for (int i = 0; i < LandingSpotsHolder.PickupLocations.Count; i++)
        {
            Passenger pass = SpawnDatalessPassenger();
            pass.AddData(GenerateData(LandingSpotsHolder.PickupLocations[i]));
            LandingSpotsHolder.Occupy(pass, pass.Info.StartingLocation);
            pass.transform.position = pass.Info.StartingLocation.SpawnPoint.position;
        }
    }

    private void SpawnPassengerOffScreen(Passenger passenger, Destination arrivingAt = null)
    {
        Destination SpawnSpot = null;
        List<Destination> shrinkingList = new List<Destination>(LandingSpotsHolder.Vacant);
        arrivingAt = passenger.Info.ArriveAt;

        while (SpawnSpot == null && shrinkingList.Count > 0)
        {
            var spot = Random.Range(0, shrinkingList.Count);
            var testSpot = shrinkingList[spot];
            var passengerPos = passenger.gameObject.transform.position;
            var testSpawnPos = testSpot.transform.position;
            var isDestinationFarEnough = (Vector3.Distance(passengerPos, testSpawnPos) >= MinDistanceApart);

            if (isDestinationFarEnough && testSpot.WaitingPassenger == null)
            {
                if(SpawnInVacantLocation(testSpot, passenger))
                {
                    SpawnSpot = testSpot;
                    MoveToUsePassenger(passenger);
                }
            }
            else
            {
                shrinkingList.RemoveAt(spot);
            }
        }

        if(SpawnSpot == null)
        {
            SpawnInVacantLocation(passenger.Info.StartingLocation, passenger);
            MoveToUsePassenger(passenger);
        }

        FillPassengerHoles(arrivingAt);
    }

    private void FillPassengerHoles(Destination lastDestination)
    {
        if (LandingSpotsHolder.Vacant.Count <= 1) return;

        var spots = new List<Destination>(LandingSpotsHolder.Vacant);

        if (spots.Contains(lastDestination)) spots.Remove(lastDestination);

        for (int i = 0; i < spots.Count; i++)
        {
            Passenger pass = SpawnDatalessPassenger();
            pass.AddData(GenerateData(spots[i]));
            LandingSpotsHolder.Occupy(pass, pass.Info.StartingLocation);
            pass.transform.position = pass.Info.StartingLocation.SpawnPoint.position;
        }
    }

    private void RemovePassengerFromTargetLocation(Passenger passenger, Destination destination)
    {
        FillPassengerHoles(destination);

        var inRocketPassenger = passengerInRocket.transform.GetChild(0).GetComponent<Passenger>();

        var passengerAtDestination = inRocketPassenger.Info.ArriveAt.WaitingPassenger;

        if(passengerAtDestination != null)
        {
            LandingSpotsHolder.Unoccupy(passengerAtDestination, passengerAtDestination.Info.StartingLocation);
            MoveToUnusePassenger(passengerAtDestination);
            passengerAtDestination.gameObject.SetActive(false);
        }

    }

    private Passenger SpawnDatalessPassenger()
    {
        Passenger pass;

        if (passengersUnused.transform.childCount > 0)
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

    private PassengerData GenerateData(Destination Spawn)
    {
        PassengerVisuals visual = Visuals.GetRandom();
        Destination destination = GetFarTargetDestination(Spawn);
        ITipTrait trait = TipTraitsManager.GetRandomTrait();
        int fare = GenerateFare(Spawn, destination);

        return new PassengerData(visual, destination, Spawn, trait, fare);
    }

    private Destination GetFarTargetDestination(Destination from)
    {
        Destination arriveSpot = null;
        List<Destination> shrinkingList = new List<Destination>(LandingSpotsHolder.PickupLocations);
        shrinkingList.Remove(from);

        while (arriveSpot == null && shrinkingList.Count > 0)
        {
            var spot = Random.Range(0, shrinkingList.Count);
            var testSpot = shrinkingList[spot];
            var startingDestination = from.gameObject.transform.position;
            var finalDestination = testSpot.transform.position;
            var isFarEnoughOnX = startingDestination.x + MinDistanceApart >= finalDestination.x || startingDestination.x - MinDistanceApart <= finalDestination.x;
            var isFarEnoughOnY = startingDestination.y + MinDistanceApart / 2 >= finalDestination.y || startingDestination.y - MinDistanceApart / 2 <= finalDestination.y;

            if (isFarEnoughOnX && isFarEnoughOnY)
            {
                return testSpot;
            }
            else
            {
                shrinkingList.RemoveAt(spot);
            }
        }

        return null;
    }

    private void ClearPassengers()
    {
        for (int i = passengersInUse.transform.childCount - 1; i >= 0; i--)
        {
            var passObj = passengersInUse.transform.GetChild(i).gameObject;
            passObj.transform.parent = passengersUnused.transform;
            passObj.SetActive(false);
        }

        LandingSpotsHolder.UnoccupyAll();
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

            LandingSpotsHolder.Occupy(pass, savedPassengers[i].StartingLocation);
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
        if (!LandingSpotsHolder.DestinationIsVacant(testSpawnSpot)) return false;

        passenger.gameObject.SetActive(true);
        passenger.transform.position = testSpawnSpot.SpawnPoint.position;
        GivePassengerData(testSpawnSpot, passenger);

        LandingSpotsHolder.Occupy(passenger, testSpawnSpot);
        testSpawnSpot.AddWaitingPassenger(passenger);
        return true;

    }
    private void GivePassengerData(Destination current, Passenger passenger)
    {
        var passData = GenerateData(current);
        passenger.AddData(passData);
    }
}