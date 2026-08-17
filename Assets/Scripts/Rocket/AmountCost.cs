[System.Serializable]
public struct AmountCost
{
    public float Amount;
    public int Cost;

    public AmountCost(float amount, int cost)
    {
        this.Amount = amount;
        this.Cost = cost;
    }
}
