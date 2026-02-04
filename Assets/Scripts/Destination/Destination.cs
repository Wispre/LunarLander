using System;
using System.Collections;
using UnityEngine;

public class Destination : MonoBehaviour
{
    public string DestinationName;
    public Transform SpawnPoint;
    public Passenger WaitingPassenger { get; private set; }

    public event Action OnLanded;
    public event Action OnLeft;

    private Vector3 offset = new Vector3(0f, 0.3f, 0f);
    private float LandingDelay = 0.5f;
    private GameObject rocket;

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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb2d))
        {
            var collissionMagnitude = rb2d.linearVelocity.magnitude;
            StartCoroutine(CheckIfLanded(rb2d));
            rocket = collision.gameObject;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (rocket != null)
        {
            StopAllCoroutines();
            rocket = null;
            Debug.Log($"Left {this.gameObject.name}");
            OnLeft?.Invoke();
        }
    }

    private IEnumerator CheckIfLanded(Rigidbody2D rb2d)
    {
        var timer = LandingDelay;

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
        OnLanded?.Invoke();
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
