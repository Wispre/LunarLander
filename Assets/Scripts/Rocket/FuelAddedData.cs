[System.Serializable]
public struct FuelAddedData
{
    public float Amount;
    public int Cost;

    public FuelAddedData(float amount, int cost)
    {
        this.Amount = amount;
        this.Cost = cost;
    }
}
