public class ThrusterForceMod : IRocketPerk
{
    public float Force {  get; private set; }

    public ThrusterForceMod(float force)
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
