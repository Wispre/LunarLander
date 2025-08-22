using System;
using System.Collections;
using UnityEngine;

public class Passenger : MonoBehaviour
{
    public static event Action<Destination> OnCompletedArrival;

    public PassengerData Info {  get; private set; }
    public float MoveSpeed;

    public void AddData(PassengerData data)
    {
        this.Info = data;
    }

    public void Arrive(Destination destination, Vector3 landingSpot)
    {
        StartCoroutine(MoveInsideDestination(landingSpot));
    }

    private IEnumerator MoveInsideDestination(Vector3 landingSpot)
    {
        while(Vector3.Distance(transform.position, landingSpot) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, landingSpot, MoveSpeed * Time.deltaTime);
            yield return null;
        }
        OnCompletedArrival?.Invoke(Info.ArriveAt);
        gameObject.SetActive(false);
    }
}
