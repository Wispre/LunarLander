using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Passenger : MonoBehaviour
{
    public static event Action<Destination, Passenger> OnCompletedArrival;
    public static event Action OnPassengerEnterShip;

    public PassengerData Info {  get; private set; }
    public float MoveSpeed;

    [Space(5)]
    [Header("UI")]
    public Button PickupButton;
    public TMP_Text FareText;
    public bool CanPickup { get; private set; } = true;

    private Coroutine PickingUpPassengerCO;

    public void AddData(PassengerData data)
    {
        this.Info = data;
        FareText.text = "$" + Mathf.CeilToInt(Info.Fare).ToString();
    }

    public void AllowPickup(bool allow)
    {
        PickupButton.gameObject.SetActive(allow);
        CanPickup = allow;
    }

    public void AllowPickup()
    {
        PickupButton.gameObject.SetActive(true);
        CanPickup = true;
    }

    public void SubscribeButton(PassengerPickupHandler pickupHandler)
    {
        PickupButton.onClick.AddListener(pickupHandler.Pickup);
    }

    public void UnsubscribeButton(PassengerPickupHandler pickupHandler)
    {
        PickupButton.onClick.RemoveListener(pickupHandler.Pickup);
    }

    public void Arrive(Destination destination, Vector3 landingSpot)
    {
        transform.position = landingSpot;
        StartCoroutine(MoveInsideDestination(destination.SpawnPoint.position));
    }

    public void EnterShip(Vector3 shipSpot)
    {
        if (PickingUpPassengerCO != null || !gameObject.activeInHierarchy) return;

        PickupButton.gameObject.SetActive(false);
        PickingUpPassengerCO = StartCoroutine(BeginShipEntering(shipSpot));
    }

    private IEnumerator BeginShipEntering(Vector3 shipSpot)
    {
        while(Vector3.Distance(transform.position, shipSpot) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, shipSpot, MoveSpeed * Time.deltaTime);
            yield return null;
        }

        gameObject.SetActive(false);
        PickingUpPassengerCO = null;
        Debug.Log($"PurpleSquare: Take me to {Info.ArriveAt} and I will give you {Info.Fare}");
        OnPassengerEnterShip?.Invoke();
    }

    private IEnumerator MoveInsideDestination(Vector3 destinationSpawnPoint)
    {
        while(Vector3.Distance(transform.position, destinationSpawnPoint) > 0f)
        {
            transform.position = Vector3.MoveTowards(transform.position, destinationSpawnPoint, MoveSpeed * Time.deltaTime);
            yield return null;
        }
        Debug.Log($"PurpleSquare: Thank you! Here is your money. <3");
        gameObject.SetActive(false);
        OnCompletedArrival?.Invoke(Info.ArriveAt, this);
    }
}
