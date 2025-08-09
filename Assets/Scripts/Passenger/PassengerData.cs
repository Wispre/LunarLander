using UnityEngine;

public class PassengerData
{
    public Sprite ProfilePicture { get; private set; }
    public Destination ArriveAt { get; private set; }
    public TipTrait TipMod { get; private set; }
    public float Fare { get; private set; }

    public PassengerData(PassengerVisuals Visuals, Destination ArriveAt, TipTrait Trait, float Amount)
    {
        this.ProfilePicture = Visuals.ProfilePicture;
        this.ArriveAt = ArriveAt;
        this.TipMod = Trait;
        this.Fare = Amount;
    }
}