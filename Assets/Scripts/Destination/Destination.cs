using System;
using System.Collections;
using UnityEngine;

public class Destination : MonoBehaviour
{
    public static event Action<Destination> OnLanded;
    public static event Action<Destination> OnLeft;

    public string DestinationName;
    public Transform SpawnPoint;
    public Passenger WaitingPassenger { get; private set; }
    public Rocket rocket { get; private set; }

    private Vector3 offset = new Vector3(0f, 0.3f, 0f);
    private float LandingDelay = 0.5f;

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
        if (rocket.CarriedPassenger == null)
        {
            if (WaitingPassenger != null)
            {
                WaitingPassenger.AllowPickup(true);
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

        if (rocket != null)
        {
            if(WaitingPassenger != null)
            {
                WaitingPassenger.AllowPickup(false);
            }

            rocket.RemoveLandedOnLocation();
            rocket = null;
            OnLeft?.Invoke(this);
            Debug.Log($"Left {this.gameObject.name}");
        }
    }

    private IEnumerator CheckIfLanded(Rigidbody2D rb2d, Collision2D collision)
    {
        var timer = LandingDelay;
        rocket = collision.gameObject.GetComponent<Rocket>();
        Debug.Log($"FOUND rocket: {rocket != null}");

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
        Debug.Log($"ship landed on {this.gameObject.name}");

        if (rocket != null)
        {
            rocket.AddLandedOnLocation(this);
            rocket.DropOffPassenger();
            LookForCustomer();
        }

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
