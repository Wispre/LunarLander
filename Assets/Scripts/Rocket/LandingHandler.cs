using System.Collections;
using UnityEngine;

public class LandingHandler : MonoBehaviour
{
    public float landingDelay;
    public Passenger passenger { get; private set; }
    public Destination landedOn { get; private set; }

    private Rigidbody2D rb;
    private Coroutine LandingCO;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        LandingCO = StartCoroutine(CheckIfLanded(collision.collider.gameObject));
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(LandingCO != null)
        {
            StopCoroutine(LandingCO);
            landedOn = null;
        }
    }

    private IEnumerator CheckIfLanded(GameObject obj)
    {
        var timer = landingDelay;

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
                    timer = landingDelay;
                }
            }

            yield return null;
        }

        landedOn = obj.GetComponent<Destination>();

        if (landedOn != null)
        {
            landedOn.Arrive(landedOn, passenger, transform.position);
        }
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

    private void CheckDestination()
    {

    }
}
