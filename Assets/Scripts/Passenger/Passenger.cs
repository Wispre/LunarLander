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
    public static event Action<Passenger> OnBeginEnteringShip;

    public PassengerData Info {  get; private set; }

    [Space(5)]
    [Header("UI")]
    public TMP_Text FareText;
    public Image TraitImage;
    public Image DestinationImage;

    private Coroutine PickingUpPassengerCO;

    public void AddData(PassengerData data)
    {
        this.Info = data;
        this.FareText.text = "$" + Mathf.CeilToInt(this.Info.Fare).ToString();
        this.TraitImage.sprite = this.Info.Trait.GetIcon();
        this.DestinationImage.sprite = this.Info.ArriveAt.GetIcon();
    }

    public void ClearData()
    {
        this.Info = null;
        this.FareText.text = string.Empty;
    }

    public int GetTotalCompensation()
    {
        if (this.Info.Trait.IsCompleted())
        {
            return this.Info.Fare + this.Info.Trait.GetFareBonus();
        }
        else
        {
            return this.Info.Fare;
        }
    }

    public void EnterShip(Rocket rocket)
    {
        if (PickingUpPassengerCO != null || !gameObject.activeInHierarchy) return;

        OnBeginEnteringShip?.Invoke(this);
        this.Info.StartingLocation.Ship.DisableMovement();
        PickingUpPassengerCO = StartCoroutine(BeginShipEntering(rocket));
    }

    public void Arrive(Destination destination, Vector3 shipSpawnDoor)
    {
        this.transform.position = shipSpawnDoor;
        StartCoroutine(MoveInsideDestination(destination.SpawnPoint.position));
    }

    public void Eject(Vector3 shipSpawnDoor)
    {
        this.gameObject.SetActive(true);
        StartCoroutine(StartEjecting(shipSpawnDoor));
    }

    private IEnumerator BeginShipEntering(Rocket rocket)
    {
        var shipSpot = rocket.gameObject.transform.position;

        while (Vector3.Distance(transform.position, shipSpot) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, shipSpot, this.Info.MoveSpeed * Time.deltaTime);
            yield return null;
        }

        rocket.CarryPassenger(this);

        this.Info.Trait.Setup();
        this.Info.Trait.Activate();

        rocket.AllowMovement();

        this.gameObject.SetActive(false);
        PickingUpPassengerCO = null;
        OnPassengerEnterShip?.Invoke(this, this.Info.StartingLocation);
    }

    private IEnumerator MoveInsideDestination(Vector3 destinationSpawnPoint)
    {
        while (Vector3.Distance(this.transform.position, destinationSpawnPoint) > 0f)
        {
            this.transform.position = Vector3.MoveTowards(this.transform.position, destinationSpawnPoint, this.Info.MoveSpeed * Time.deltaTime);
            yield return null;
        }

        this.Info.Trait.Reset();
        gameObject.SetActive(false);
        OnCompletedArrival?.Invoke(this, this.Info.ArriveAt);
    }

    private IEnumerator StartEjecting(Vector3 shipDoor)
    {
        OnEjectStarted?.Invoke(this);
        var duration = 2f;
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
}
