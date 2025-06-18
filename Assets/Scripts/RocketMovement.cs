using System.ComponentModel;
using UnityEngine;
using UnityEngine.InputSystem;

public class RocketMovement : MonoBehaviour
{
	private float horizontal;
	private int moveForward;

	private Rigidbody2D rb;

	public void GetLeftThrusterInput(InputAction.CallbackContext ctx)
	{
        if (ctx.started)
        {
            horizontal--;
            moveForward++;
        }
        else if (ctx.canceled)
        {
            horizontal++;
            moveForward--;
        }
    }

    public void GetRightThrusterInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            horizontal++;
            moveForward++;
        }
        else if (ctx.canceled)
        {
            horizontal--;
            moveForward--;
        }
    }

    private void FixedUpdate()
    {
		if (moveForward > 0)
		{
			rb.AddForce(transform.up * 8, ForceMode2D.Force);
		}
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
}
