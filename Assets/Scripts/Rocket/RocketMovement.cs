using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class RocketMovement : MonoBehaviour
{
    public Action OnLeftInputStarted;
    public Action OnRightInputStarted;
    public Action OnLeftInputFinished;
    public Action OnRightInputFinished;

    public float ThrusterForce = 8f;
    public float Torque = 2f;
    public bool InverseControls;
    public bool AllowMovement { get; private set; } = true;

    public Transform LeftThruster;
    public Transform RightThruster;
    public Transform RotationPivot;

	private float horizontal;
	private int moveForward;

	private Rigidbody2D rb;
    private Refuel Fuel;
    private RocketStats stats;
    private Coroutine fuelCO;
    
    public void UseMoveInputs()
    {
        AllowMovement = true;
    }

    public void DontUseMoveInputs()
    {
        AllowMovement = false;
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

    private void FixedUpdate()
    {
        ControlThrusters();
        ClampVelocity();
    }

    private void ClampVelocity()
    {
        if (rb.linearVelocity.magnitude > WorldGravity.MaxVelocity)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, WorldGravity.MaxVelocity);
        }
    }

    private void RotateAndMove(float degrees)
    {
        rb.MoveRotation(RotationPivot.rotation.eulerAngles.z - degrees);
        rb.AddForce(transform.up * 3, ForceMode2D.Force);
    }

    private void ControlThrusters()
    {
        if (!AllowMovement)
        {
            StopFuelConsumption();
            return;
        }

        if (moveForward > 0 && Fuel.Gas > 0f)
        {
            StartFuelComsumption();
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
                rb.AddForce(transform.up * ThrusterForce, ForceMode2D.Force);
            }

            rb.angularVelocity = 0f;
        }
        else
        {
            StopFuelConsumption();
        }
    }

    private void StartFuelComsumption()
    {
        if (!AllowMovement) return;

        if(fuelCO == null)
        {
            fuelCO = StartCoroutine(UseFuel());
        }
    }

    private void StopFuelConsumption()
    {
        if(fuelCO != null)
        {
            StopCoroutine(fuelCO);
            fuelCO = null;
        }
    }

    private IEnumerator UseFuel()
    {
        while(Fuel.Gas > 0f)
        {
            Fuel.Gas -= Time.deltaTime;
            yield return null;
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Fuel = GetComponent<Refuel>();
        stats = GetComponent<RocketStats>();
    }

    private void OnEnable()
    {
        Passenger.OnPassengerEnterShip += UseMoveInputs;
    }

    private void OnDisable()
    {
        Passenger.OnPassengerEnterShip -= UseMoveInputs;

        AllowMovement = false;
        horizontal = 0;
        moveForward = 0;

        StopAllCoroutines();
    }
}