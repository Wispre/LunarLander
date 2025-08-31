using System;
using System.Collections;
using UnityEngine;

public class Passenger : MonoBehaviour
{
    public static event Action<Destination, Passenger> OnCompletedArrival;
    public static event Action OnPassengerEnterShip;

    public PassengerData Info {  get; private set; }
    public float MoveSpeed;

    private Coroutine PickingUpPassengerCO;

    public void AddData(PassengerData data)
    {
        this.Info = data;
    }

    public void Arrive(Destination destination, Vector3 landingSpot)
    {
        transform.position = landingSpot;
        StartCoroutine(MoveInsideDestination(destination.SpawnPoint.position));
    }

    public void EnterShip(Vector3 shipSpot)
    {
        if (PickingUpPassengerCO != null || !gameObject.activeInHierarchy) return;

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
            Debug.Log("Moving in");
        }
        Debug.Log($"PurpleSquare: Thank you! Here is your money. <3");
        gameObject.SetActive(false);
        OnCompletedArrival?.Invoke(Info.ArriveAt, this);
    }
}
