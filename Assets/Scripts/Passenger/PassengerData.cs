using UnityEngine;

public class PassengerData
{
    public Sprite ProfilePicture { get; private set; }
    public Destination ArriveAt { get; private set; }
    public Destination StartingLocation { get; private set; }
    public ITipTrait Trait { get; private set; }
    public float Fare { get; private set; }

    public PassengerData(PassengerVisuals visuals, Destination arriveAt, Destination startingLocations, ITipTrait Trait, float amount)
    {
        this.ProfilePicture = visuals.ProfilePicture;
        this.ArriveAt = arriveAt;
        this.Trait = Trait;
        this.Fare = amount;
    }
}