using System;
using UnityEngine;

public class Passenger : MonoBehaviour
{
    public static event Action<Destination> OnCompletedArrival;

    public PassengerData info {  get; private set; }

    public void AddData(PassengerData data)
    {
        this.info = data;
    }

    public void Arrive()
    {
        OnCompletedArrival?.Invoke(info.ArriveAt);
    }
}
