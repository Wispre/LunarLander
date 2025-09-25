using UnityEngine;

public class DemolitionistTrait : ITipTrait
{
    private TipTraitDependencies dependencies;
    private int bumpTip = 3;
    private int minDamage = 4;
    private bool isComplete = false;
    private int fareBonus;

    public void Setup(TipTraitDependencies dependencies)
    {
        this.dependencies = dependencies;
        Activate();
    }
    public void Activate()
    {
        dependencies.OnShipTookDamage += CheckCollision;
    }

    public void Deactivate()
    {
        dependencies.OnShipTookDamage -= CheckCollision;
    }
    private void CheckCollision(int amount)
    {
        if(amount >= minDamage)
        {
            fareBonus += bumpTip;
        }
    }

    public bool IsCompleted()
    {
        return isComplete;
    }

    public int GetFareBonus()
    {
        return fareBonus;
    }
}