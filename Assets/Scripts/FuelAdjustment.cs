public struct FuelAdjustment
{
    public float current;
    public float capacity;
    public float change;

    public FuelAdjustment(float current, float capacity)
    {
        this.current = current;
        this.capacity = capacity;
        this.change = current / capacity;
    }
}
