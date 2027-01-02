using UnityEngine;

public class PassengerData
{
    public Sprite ProfilePicture { get; private set; }
    public Destination ArriveAt { get; private set; }
    public Destination StartingLocation { get; private set; }
    public ITipTrait Trait { get; private set; }
    public int Fare { get; private set; }
    public float MoveSpeed { get; private set; } = 1f;

    public PassengerData(PassengerVisuals visuals, Destination arriveAt, Destination startingLocations, ITipTrait trait, int amount)
    {
        this.ProfilePicture = visuals.ProfilePicture;
        this.ArriveAt = arriveAt;
        this.StartingLocation = startingLocations;
        this.Trait = trait;
        this.Fare = amount;
    }
}