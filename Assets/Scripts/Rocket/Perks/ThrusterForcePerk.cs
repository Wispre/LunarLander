using UnityEngine;

public class ThrusterForcePerk : MonoBehaviour, RocketPerk
{
    [SerializeField] private float force;

    public void Equipt(Rocket rocket)
    {
        rocket.AdjustThrusterForce(force);
    }

    public void Unequip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(-force);
    }
}
