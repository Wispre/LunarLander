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

    public event Action<bool> OnRocketCanMoveUpdated;

    public event Action OnEmptyGasTank;

    public float ThrusterForce = 8f;
    public float Torque = 2f;
    public bool InverseControls;
    public bool RocketCanMove { get; private set; } = false;

    public Transform RotationPivot;
    [Range(1f, 5f)]
    public float FuelUsageRate = 5f;

	private float horizontal;
	private int moveForward;
    private bool inputIsHeld;

	private Rigidbody2D rb2d;

    public float Fuel { get; private set; } = 100f;

    private void Awake()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }

    public void AllowMovement()
    {
        RocketCanMove = true;
        OnRocketCanMoveUpdated?.Invoke(RocketCanMove);
    }

    public void DontAllowMovement()
    {
        RocketCanMove = false;
        OnRocketCanMoveUpdated?.Invoke(RocketCanMove);
    }

    public void InverseThrusters(bool areInverted)
    {
        InverseControls = areInverted;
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
        if (ControlThrusters())
        {
            UseFuel();
        }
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

    private void UseFuel()
    {
        if (Fuel > 0)
        {
            Fuel -= Time.deltaTime * FuelUsageRate;

            if(Fuel <= 0f)
            {
                OnEmptyGasTank?.Invoke();
            }
        }
        else
        {
            Fuel = 0;
        }
    }

    private bool ControlThrusters()
    {
        if (!RocketCanMove) return false;
        if (Fuel <= 0) return false;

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

            return true;
        }
        else
        {
            inputIsHeld = false;
            OnInputCanceled?.Invoke();

            return false;
        }
    }
}