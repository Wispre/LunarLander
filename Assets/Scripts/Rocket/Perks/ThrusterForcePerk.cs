public class ThrusterForcePerk : RocketPerk
{
    public float Force {  get; private set; }

    public ThrusterForcePerk(float force)
    {
        this.Force = force;
    }

    public void Equip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(Force);
    }

    public void Unequip(Rocket rocket)
    {
        rocket.AdjustThrusterForce(-Force);
    }
}
