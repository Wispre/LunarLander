using UnityEngine;

public class PassengerData
{
    public Sprite ProfilePicture { get; private set; }
    public Destination ArriveAt { get; private set; }
    public Destination StartingLocation { get; private set; }
    public TipTrait TipMod { get; private set; }
    public float Fare { get; private set; }

    public PassengerData(PassengerVisuals visuals, Destination arriveAt, Destination startingLocations,TipTrait Trait, float amount)
    {
        this.ProfilePicture = visuals.ProfilePicture;
        this.ArriveAt = arriveAt;
        this.TipMod = Trait;
        this.Fare = amount;
    }
}