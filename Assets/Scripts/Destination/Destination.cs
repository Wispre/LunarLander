using System;
using System.Collections;
using UnityEngine;

public class Destination : MonoBehaviour
{
    public static event Action<Destination> OnLanded;
    public static event Action<Destination> OnLeft;

    public event Action<Rocket> OnlandedLocal;
    public event Action<Rocket> OnLeftLocal;

    public string DestinationName;
    public Transform SpawnPoint;
    public Passenger WaitingPassenger { get; private set; }
    public Rocket Ship { get; private set; }

    public DestinationDataSO DataSO;

    public Vector3 offset { get; private set; } = new Vector3(0f, 0.3f, 0f);
    private float LandingDelay = 0.5f;

    public Sprite GetIcon()
    {
        return DataSO.DestinationIcon;
    }

    public void AddWaitingPassenger(Passenger passenger)
    {
        WaitingPassenger = passenger;
    }

    public void RemoveWaitingPassenger()
    {
        WaitingPassenger = null;
    }

    public Vector3 GetCoordinates()
    {
        return transform.position + offset;
    }

    public void LookForCustomer()
    {
        if (Ship.CarriedPassenger == null)
        {
            if (WaitingPassenger != null)
            {
                WaitingPassenger.AllowPickup(true);
                Ship.Pickup();
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb2d))
        {
            var collissionMagnitude = rb2d.linearVelocity.magnitude;
            StartCoroutine(CheckIfLanded(rb2d, collision));  
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        StopAllCoroutines();

        if (Ship != null)
        {
            if(WaitingPassenger != null)
            {
                WaitingPassenger.AllowPickup(false);
            }

            Ship.RemoveLandedOnLocation();
            OnLeftLocal?.Invoke(Ship);
            Ship = null;
            OnLeft?.Invoke(this);
        }
    }

    private IEnumerator CheckIfLanded(Rigidbody2D rb2d, Collision2D collision)
    {
        var timer = LandingDelay;
        Ship = collision.gameObject.GetComponent<Rocket>();

        while (timer > 0f)
        {
            if (rb2d.linearVelocity.magnitude < 0.001f)
            {
                if (RightSideUpCheck())
                {
                    timer -= Time.deltaTime;
                }
                else
                {
                    timer = LandingDelay;
                }
            }
            yield return null;
        }

        if (Ship != null)
        {
            Ship.AddLandedOnLocation(this);
            Ship.DropOffPassenger();
            LookForCustomer();
        }

        OnlandedLocal?.Invoke(Ship);
        OnLanded?.Invoke(this);
    }

    private bool RightSideUpCheck()
    {
        if (transform.rotation.z > -1f && transform.rotation.z < 1f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
