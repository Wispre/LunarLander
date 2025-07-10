using Unity.Cinemachine;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public CinemachineImpulseSource ShakeSource;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(rb.linearVelocity.magnitude > 0.1f)
        {
            var direction = rb.linearVelocity.normalized * 0.01f;

            ShakeSource.GenerateImpulseAtPositionWithVelocity(transform.position, direction);
            Debug.Log(rb.linearVelocity);
        }
    }
}
