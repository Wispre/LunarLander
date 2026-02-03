using System;
using System.Collections;
using UnityEngine;

public class LandingHandler : MonoBehaviour
{
    public float LandingDelay;

    private Rigidbody2D rb;
    private Coroutine LandingCO;

    private Passenger buttonSubbedPassenger;
    private PassengerPickupHandler pickupHandler;

    private float collidedTooHardValue = 0.04f;
    private float maxCollisionValueForMaxDamage = 1f;

    private float minDamagaeFromHardHit = 20f;
    private float maxDamageFromHardHit = 50f;

    private bool canTakeHardHitDamage = true;
    private float delayBetweenHardCollision = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pickupHandler = GetComponent<PassengerPickupHandler>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var collissionMagnitude = rb.linearVelocity.magnitude;
        if (collissionMagnitude >= collidedTooHardValue && canTakeHardHitDamage)
        {
            StartCoroutine(StartHardHitTimer());

            float t = Mathf.InverseLerp(collidedTooHardValue, maxCollisionValueForMaxDamage, collissionMagnitude);
            var damageTaken = Mathf.Lerp(minDamagaeFromHardHit, maxDamageFromHardHit, t);
        }

        if (gameObject.activeInHierarchy) return;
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
        }
    }

    private IEnumerator StartHardHitTimer()
    {
        var timer = 0f;
        canTakeHardHitDamage = false;

        while (timer < delayBetweenHardCollision)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        canTakeHardHitDamage = true;
    }
}