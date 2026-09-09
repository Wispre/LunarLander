using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Passenger : MonoBehaviour
{
    public static event Action<Passenger, Destination> OnCompletedArrival;
    public static event Action<Passenger, Destination> OnPassengerEnterShip;
    public static event Action<Passenger> OnEjectStarted;
    public static event Action<Passenger> OnEjectFinished;

    public PassengerData Info {  get; private set; }
    public float MoveSpeed;

    [Space(5)]
    [Header("UI")]
    public TMP_Text FareText;
    public Image TraitImage;
    public Image DestinationImage;
    public bool CanPickup { get; private set; } = true;

    private Coroutine PickingUpPassengerCO;
    private Destination spawnedLocation;
    private PassengerSpawner spawner;

    public void AddData(PassengerData data, Destination spawnedLocation, PassengerSpawner spawner)
    {
        this.Info = data;
        this.spawnedLocation = spawnedLocation;
        this.spawner = spawner;
        FareText.text = "$" + Mathf.CeilToInt(Info.Fare).ToString();
    }

    public int GetTotalCompensation()
    {
        if (Info.Trait.IsCompleted())
        {
            return Info.Fare + Info.Trait.GetFareBonus();
        }
        else
        {
            return Info.Fare;
        }
    }

    public void AllowPickup(bool allow)
    {
        CanPickup = allow;
    }

    public void Arrive(Destination destination, Vector3 shipSpawnDoor)
    {
        transform.position = shipSpawnDoor;
        StartCoroutine(MoveInsideDestination(destination.SpawnPoint.position));
    }

    public void Eject(Vector3 shipSpawnDoor)
    {
        StartCoroutine(StartEjecting(shipSpawnDoor));
    }

    public void EnterShip(Rocket rocket)
    {
        if (PickingUpPassengerCO != null || !gameObject.activeInHierarchy) return;

        spawnedLocation.Ship.DisableMovement();
        PickingUpPassengerCO = StartCoroutine(BeginShipEntering(rocket));

    }

    private IEnumerator StartEjecting(Vector3 shipDoor)
    {
        OnEjectStarted?.Invoke(this);
        var duration = 5f;
        this.gameObject.transform.position = shipDoor;

        while (duration > 0)
        {
            duration -= Time.deltaTime;

            this.gameObject.transform.position += new Vector3(0f, 1f * Time.deltaTime, 0f);

            var scaleMod = 0.5f * Time.deltaTime;

            this.gameObject.transform.localScale -= new Vector3(scaleMod, scaleMod, scaleMod);
            if(this.gameObject.transform.localScale.x < 0.001f)
            {
                duration = 0f;
            }

            yield return null;
        }

        this.gameObject.transform.localScale = Vector3.one;
        this.gameObject.SetActive(false);
        OnEjectFinished?.Invoke(this);
    }

    private IEnumerator BeginShipEntering(Rocket rocket)
    {
        var shipSpot = rocket.gameObject.transform.position;

        while(Vector3.Distance(transform.position, shipSpot) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, shipSpot, MoveSpeed * Time.deltaTime);
            yield return null;
        }

        rocket.CarryPassenger(this);

        Info.Trait.Setup();
        Info.Trait.Activate();

        rocket.AllowMovement();

        gameObject.SetActive(false);
        PickingUpPassengerCO = null;
        OnPassengerEnterShip?.Invoke(this, spawnedLocation);
    }

    private IEnumerator MoveInsideDestination(Vector3 destinationSpawnPoint)
    {
        while(Vector3.Distance(transform.position, destinationSpawnPoint) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destinationSpawnPoint, MoveSpeed * Time.deltaTime);
            yield return null;
        }

        Info.Trait.Reset();
        gameObject.SetActive(false);
        OnCompletedArrival?.Invoke(this, Info.ArriveAt);
    }
}
