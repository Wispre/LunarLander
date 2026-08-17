using UnityEngine;

public class DemolitionistTrait : ITipTrait
{
    public Rocket rocket;

    private DemolitionistPerkSO perkData;
    private bool isComplete = false;
    private int fareBonus = 0;

    public void Setup()
    {
        rocket = GameObject.FindGameObjectWithTag("Player").GetComponent<Rocket>();
    }
    
    public void AddSOData(DemolitionistPerkSO data)
    {
        perkData = data;
    }

    public void Activate()
    {
        rocket.OnHealthAdjusted += CheckCollision;
    }

    public void Deactivate()
    {
        rocket.OnHealthAdjusted -= CheckCollision;
        Reset();
    }
    private void CheckCollision(ValueAdjustment amount)
    {
        if(amount.current >= perkData.minDamage)
        {
            fareBonus += perkData.bumpTip;
        }
    }

    public bool IsCompleted()
    {
        isComplete = true;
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

    public Sprite GetIcon()
    {
        return perkData.Icon;
    }
}