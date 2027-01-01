public struct ValueAdjustment
{
    public float current;
    public float capacity;
    public float change;

    public ValueAdjustment(float current, float capacity)
    {
        this.current = current;
        this.capacity = capacity;
        this.change = current / capacity;
    }
}
