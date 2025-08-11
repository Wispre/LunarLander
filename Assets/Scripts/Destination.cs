using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destination : MonoBehaviour
{
    public string DestinationName;
    public PassengerData CurrentPassenger;
    public Transform SpawnPoint;

    private Vector3 offset = new Vector3(0f, 0.3f, 0f);
    private List<IDestinationInteractable> interactables = new();

    public void Arrive()
    {
        Debug.Log($"Arrived at {DestinationName}");
    }

    public Vector3 GetCoordinates()
    {
        return transform.position + offset;
    }
}
