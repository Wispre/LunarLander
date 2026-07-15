using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class RocketMovement: MonoBehaviour
{
    public event Action OnLeftInputStarted;
    public event Action OnRightInputStarted;
    public event Action OnLeftInputFinished;
    public event Action OnRightInputFinished;

    public event Action OnInputStarted;
    public event Action OnInputCanceled;

    public float ThrusterForce = 8f;
    public float Torque = 2f;
    public bool InverseControls;
    public bool RocketCanMove { get; private set; } = true;

    public Transform RotationPivot;

	private float horizontal;
	private int moveForward;
    private bool inputIsHeld;
    //private PlayerInput inputPlayer;

	private Rigidbody2D rb2d;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
        //inputPlayer = GetComponent<PlayerInput>();
    }

    public void AllowMovement()
    {
        rb2d.bodyType = RigidbodyType2D.Dynamic;
        //inputPlayer.enabled = true;
        RocketCanMove = true;
    }

    public void DontAllowMovement()
    {
        rb2d.bodyType = RigidbodyType2D.Kinematic;
        //inputPlayer.enabled = false;
        RocketCanMove = false;
        horizontal = 0;
        moveForward = 0;
    }

    public void InverseThrusters(bool areInverted)
    {
        InverseControls = areInverted;
    }

	public void GetLeftThrusterInput(InputAction.CallbackContext ctx)
	{
        if (!RocketCanMove) return;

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
        if (!RocketCanMove) return;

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
        if (!RocketCanMove)
        {
            return;
        }

        if (moveForward > 0)
        {
            if (!inputIsHeld)
            {
                inputIsHeld = true;
                OnInputStarted?.Invoke();
            }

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
        else if (inputIsHeld)
        {
            inputIsHeld = false;
            OnInputCanceled?.Invoke();
        }
    }
}