using UnityEngine;

public abstract class RocketModSO : ScriptableObject
{
    public string ModName;
    [TextArea(5, 5)]
    public string FlavorText;
    [TextArea(5,5)]
    public string TechnicalDescription;
    public Sprite Icon;

    public virtual void Equip(Rocket rocket) { }
    public virtual void Unequip(Rocket rocket) { }
}
