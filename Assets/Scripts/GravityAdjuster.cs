using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GravityAdjuster : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.gravityScale = WorldGravity.GravityScale;
    }

    private void Update()
    {
        if(rb.gravityScale != WorldGravity.GravityScale)
        {
            rb.gravityScale = WorldGravity.GravityScale;
        }
    }
}