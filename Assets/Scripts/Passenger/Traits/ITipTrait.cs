using UnityEngine;

public interface ITipTrait
{
    public void Setup();
    public void Activate();
    public void Deactivate();
    public bool IsCompleted();
    public int GetFareBonus();
    public void Reset();
    public Sprite GetIcon();
}
