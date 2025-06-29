using UnityEngine;
using UnityEngine.InputSystem;

public class RocketMovement : MonoBehaviour
{
    public Transform LeftThruster;
    public Transform RightThruster;
    public Transform RotationPivot;

	private float horizontal;
	private int moveForward;

    public bool inverseControls;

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
            if(horizontal < 0)
            {
                if (inverseControls)
                {
                    RotateAndMove(2f);
                }
                else
                {
                    RotateAndMove(-2f);
                }
            }
            else if (horizontal > 0)
            {
                if (inverseControls)
                {
                    RotateAndMove(-2f);
                }
                else
                {
                    RotateAndMove(2f);
                }
            }
            else
            {
                rb.AddForce(transform.up * 8, ForceMode2D.Force);
            }

            rb.angularVelocity = 0f;
        }
    }

    private void RotateAndMove(float degrees)
    {
        rb.MoveRotation(RotationPivot.rotation.eulerAngles.z - degrees);
        rb.AddForce(transform.up * 3, ForceMode2D.Force);
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
}
