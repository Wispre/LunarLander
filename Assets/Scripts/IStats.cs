public interface IStats
{
    public int GetStat(StatType statType);

    public void AddStat(StatType statType, int amount);
    public void ResetStat(StatType stateType);
}

public enum StatType
{
    Gold
}
