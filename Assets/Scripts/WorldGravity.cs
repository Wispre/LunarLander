using UnityEngine;

public class WorldGravity : MonoBehaviour
{
    public static float GravityScale;
    public float GravityScaling = 0.5f;

    private void Awake()
    {
        GravityScale = GravityScaling;
    }

    private void OnValidate()
    {
        GravityScale = GravityScaling;
    }
}
