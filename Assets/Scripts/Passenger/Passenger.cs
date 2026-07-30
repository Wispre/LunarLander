using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Passenger : MonoBehaviour
{
    public static event Action<Destination, Passenger> OnCompletedArrival;
    public static event Action<Destination> OnPassengerEnterShip;

    public PassengerData Info {  get; private set; }
    public float MoveSpeed;

    [Space(5)]
    [Header("UI")]
    public Button PickupButton;
    public TMP_Text FareText;
    public bool CanPickup { get; private set; } = true;

    private Coroutine PickingUpPassengerCO;
    private Destination spawnedLocation;

    public void AddData(PassengerData data, Destination spawnedLocation)
    {
        this.Info = data;
        this.spawnedLocation = spawnedLocation;
        FareText.text = "$" + Mathf.CeilToInt(Info.Fare).ToString();
    }

    public void AllowPickup(bool allow)
    {
        PickupButton.gameObject.SetActive(allow);
        CanPickup = allow;
    }

    public void Arrive(Destination destination, Vector3 shipSpawnDoor)
    {
        transform.position = shipSpawnDoor;
        StartCoroutine(MoveInsideDestination(destination.SpawnPoint.position));
    }

    public void EnterShip(Rocket rocket)
    {
        if (PickingUpPassengerCO != null || !gameObject.activeInHierarchy) return;

        PickupButton.gameObject.SetActive(false);
        PickingUpPassengerCO = StartCoroutine(BeginShipEntering(rocket));

    }

    public void EnterShip()
    {
        spawnedLocation.rocket.DisableMovement();
        EnterShip(spawnedLocation.rocket);
    }

    private IEnumerator BeginShipEntering(Rocket rocket)
    {
        var shipSpot = rocket.gameObject.transform.position;

        while(Vector3.Distance(transform.position, shipSpot) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, shipSpot, MoveSpeed * Time.deltaTime);
            yield return null;
        }

        gameObject.SetActive(false);
        StopCoroutine(PickingUpPassengerCO);
        PickingUpPassengerCO = null;
        Debug.Log($"PurpleSquare: Take me to {Info.ArriveAt} and I will give you {Info.Fare}. If you want to get a tip. " +
            $"You have to satisfy my {Info.Trait.GetType()}");
        OnPassengerEnterShip?.Invoke(spawnedLocation);
        rocket.CarryPassenger(this);
        rocket.AllowMovement();
        Info.Trait.Setup();
        Info.Trait.Activate();
    }

    private IEnumerator MoveInsideDestination(Vector3 destinationSpawnPoint)
    {
        while(Vector3.Distance(transform.position, destinationSpawnPoint) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destinationSpawnPoint, MoveSpeed * Time.deltaTime);
            yield return null;
        }
        Debug.Log($"PurpleSquare: Thank you! I will give you ${Info.Fare}. A tip? Lets see what I have. Here " +
            $"take ${Info.Trait.GetFareBonus()}");

        Info.Trait.Reset();
        gameObject.SetActive(false);
        OnCompletedArrival?.Invoke(Info.ArriveAt, this);
    }
}
