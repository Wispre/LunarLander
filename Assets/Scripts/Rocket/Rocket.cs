using System;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    [SerializeField] private RocketMovement movement;

    private void Awake()
    {
        movement = GetComponent<RocketMovement>();
    }

    public void AllowMovement()
    {
        movement.AllowMovement();
    }

    public void DisableMovement()
    {
        movement.DontAllowMovement();
    }
}
