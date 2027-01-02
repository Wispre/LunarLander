using System.Collections.Generic;
using UnityEngine;

public class DestinationsHolder : MonoBehaviour
{
    public Destination Home;
    public List<Destination> PickupLocations;

    public List<Destination> Occupied { get; private set; } = new();
    public List<Destination> Vacant { get; private set; } = new();

    private void Awake()
    {
        Vacant = new List<Destination>(PickupLocations);
    }

    private void OnEnable()
    {
        Passenger.OnPassengerEnterShip += Unoccupy;
    }

    private void OnDisable()
    {
        Passenger.OnPassengerEnterShip -= Unoccupy;
    }

    public bool DestinationIsVacant(Destination destination)
    {
        if (Vacant.Contains(destination))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void Occupy(Passenger passenger, Destination destination)
    {
        if (Vacant.Contains(destination))
        {
            Occupied.Add(destination);
            Vacant.Remove(destination);
            destination.AddWaitingPassenger(passenger);
        }
    }

    public void Unoccupy(Passenger passenger, Destination destination)
    {
        if (Occupied.Contains(destination))
        {
            Vacant.Add(destination);
            Occupied.Remove(destination);
            destination.RemoveWaitingPassenger();
        }
    }

    public void UnoccupyAll()
    {
        foreach(Destination destination in Occupied)
        {
            destination.WaitingPassenger.gameObject.SetActive(false);
            destination.RemoveWaitingPassenger();
            Vacant.Add(destination);
        }
        Occupied.Clear();
    }
}
