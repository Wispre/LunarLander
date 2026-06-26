using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RocketMovement: MonoBehaviour
{
    public Action OnLeftInputStarted;
    public Action OnRightInputStarted;
    public Action OnLeftInputFinished;
    public Action OnRightInputFinished;

    public float ThrusterForce = 8f;
    public float Torque = 2f;
    public bool InverseControls;
    public bool MoveRocket { get; private set; } = true;

    public Transform LeftThruster;
    public Transform RightThruster;
    public Transform RotationPivot;

	private float horizontal;
	private int moveForward;

	private Rigidbody2D rb2d;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    public void AllowMovement()
    {
        MoveRocket = true;
    }

    public void DontAllowMovement()
    {
        MoveRocket = false;
        horizontal = 0;
        moveForward = 0;
    }

    public void InverseThrusters(bool maybe)
    {
        InverseControls = maybe;
    }

	public void GetLeftThrusterInput(InputAction.CallbackContext ctx)
	{
        if (ctx.started)
        {
            horizontal++;
            moveForward++;
            OnLeftInputStarted?.Invoke();
        }
        else if (ctx.canceled)
        {
            horizontal--;
            moveForward--;
            OnLeftInputFinished?.Invoke();
        }
    }

    public void GetRightThrusterInput(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            horizontal--;
            moveForward++;
            OnRightInputStarted?.Invoke();
        }
        else if (ctx.canceled)
        {
            horizontal++;
            moveForward--;
            OnRightInputFinished?.Invoke();
        }
    }

    public void FixedUpdate()
    {
        ControlThrusters();
        ClampVelocity();
    }

    private void ClampVelocity()
    {
        if (rb2d.linearVelocity.magnitude > WorldGravity.MaxVelocity)
        {
            rb2d.linearVelocity = Vector3.ClampMagnitude(rb2d.linearVelocity, WorldGravity.MaxVelocity);
        }
    }

    private void RotateAndMove(float degrees)
    {
        rb2d.MoveRotation(RotationPivot.rotation.eulerAngles.z - degrees);
        rb2d.AddForce(transform.up * 3, ForceMode2D.Force);
    }

    private void ControlThrusters()
    {
        if (!MoveRocket)
        {
            return;
        }

        if (moveForward > 0)
        {
            if (horizontal < 0)
            {
                if (InverseControls)
                {
                    RotateAndMove(Torque);
                }
                else
                {
                    RotateAndMove(-Torque);
                }
            }
            else if (horizontal > 0)
            {
                if (InverseControls)
                {
                    RotateAndMove(-Torque);
                }
                else
                {
                    RotateAndMove(Torque);
                }
            }
            else
            {
                rb2d.AddForce(transform.up * ThrusterForce, ForceMode2D.Force);
            }

            rb2d.angularVelocity = 0f;
        }
    }
}