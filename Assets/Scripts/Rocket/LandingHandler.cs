using System;
using System.Collections;
using UnityEngine;

public class LandingHandler : MonoBehaviour
{
    public event Action<Destination> OnLanded;

    public float LandingDelay;
    public Destination LandedOn { get; private set; }

    private Rigidbody2D rb;
    private Coroutine LandingCO;

    private Passenger buttonSubbedPassenger;
    private PassengerPickupHandler pickupHandler;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pickupHandler = GetComponent<PassengerPickupHandler>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.gameObject.TryGetComponent<Destination>(out Destination destinationLandedOn))
        {
            LandingCO = StartCoroutine(CheckIfLanded(destinationLandedOn));
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(LandingCO != null)
        {
            StopCoroutine(LandingCO);
            
            if(buttonSubbedPassenger != null)
            {
                buttonSubbedPassenger.UnsubscribeButton(pickupHandler);
                buttonSubbedPassenger.AllowPickup(false);
                buttonSubbedPassenger = null;
            }

            LandedOn = null;
        }
    }

    private IEnumerator CheckIfLanded(Destination destination)
    {
        var timer = LandingDelay;

        while(timer > 0f)
        {
            if (rb.linearVelocity.magnitude < 0.001f)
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

        LandedOn = destination;

        if(LandedOn.WaitingPassenger != null)
        {
            LandedOn.WaitingPassenger.AllowPickup(true);
            buttonSubbedPassenger = LandedOn.WaitingPassenger;
            buttonSubbedPassenger.SubscribeButton(pickupHandler);
        }

        OnLanded?.Invoke(LandedOn);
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
