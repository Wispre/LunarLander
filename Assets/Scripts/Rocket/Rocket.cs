using UnityEngine;
using UnityEngine.InputSystem;

public class Rocket : MonoBehaviour
{
    [SerializeField] private RocketMovement movement;

    private Rigidbody2D rb2d;
    private PlayerInput playerInputs;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerInputs = GetComponent<PlayerInput>();
    }

    public void AllowMovement()
    {
        rb2d.bodyType = RigidbodyType2D.Dynamic;
        playerInputs.enabled = true;
    }

}
