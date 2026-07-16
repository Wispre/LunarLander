using UnityEngine;

public class DemolitionistTrait : ITipTrait
{
    private int bumpTip = 3;
    private int minDamage = 4;
    private bool isComplete = false;
    private int fareBonus = 1;
    public void Setup()
    {

    }

    public void Activate()
    {
        
    }

    public void Deactivate()
    {
        
        Reset();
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

    public void Reset()
    {
        isComplete = false;
        fareBonus = 0;
    }
}