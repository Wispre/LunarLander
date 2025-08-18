using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destination : MonoBehaviour
{
    public string DestinationName;
    public Passenger CurrentPassenger;
    public Transform SpawnPoint;

    private Vector3 offset = new Vector3(0f, 0.3f, 0f);
    private List<IDestinationInteractable> interactables = new();

    public void Arrive(Destination arrivedAt)
    {
        if(CurrentPassenger != null && CurrentPassenger.info.ArriveAt == arrivedAt)
        {
            DeliverPassenger();
        }
        else
        {
            /// show all available options to player with UI
            /// Gas
            /// Pickup
        }
    }

    public Vector3 GetCoordinates()
    {
        return transform.position + offset;
    }

    private void DeliverPassenger()
    {

    }
}
