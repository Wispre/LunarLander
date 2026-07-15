using System;
using UnityEngine;

public class WorldGravity : MonoBehaviour
{
    public static event Action OnUpdatedValues;

    public static float GravityScale;
    public static float MaxVelocity;

    public float GravityScaling = 0.5f;
    public float TerminalVelocity = 8f;

    private void Awake()
    {
        GravityScale = GravityScaling;
        MaxVelocity = TerminalVelocity;
    }

    private void OnValidate()
    {
        GravityScale = GravityScaling;
        MaxVelocity = TerminalVelocity;

        OnUpdatedValues?.Invoke();
    }
}
