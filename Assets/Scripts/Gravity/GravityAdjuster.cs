using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class GravityAdjuster : MonoBehaviour
{
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        WorldGravity.OnUpdatedValues += UpdateValues;
    }

    private void OnDisable()
    {
        WorldGravity.OnUpdatedValues -= UpdateValues;
    }

    private void Start()
    {
        rb.gravityScale = WorldGravity.GravityScale;
    }

    private void UpdateValues()
    {
        rb.gravityScale = WorldGravity.GravityScale;
    }
}