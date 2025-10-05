public interface ITipTrait
{
    public void Setup(TipTraitDependencies dependencies);
    public void Activate();
    public void Deactivate();
    public bool IsCompleted();
    public int GetFareBonus();
    public void Reset();
}
