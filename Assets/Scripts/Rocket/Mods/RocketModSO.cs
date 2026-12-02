using UnityEngine;
using UnityEngine.Localization;

public abstract class RocketModSO : ScriptableObject
{
    public LocalizedString ModName;
    public LocalizedString FlavorText;
    public LocalizedString TechnicalDescription;

    public Sprite Icon;

    public virtual void Equip(Rocket rocket) { }
    public virtual void Unequip(Rocket rocket) { }

    public virtual LocalizedString GetTechnicalDescription() { return TechnicalDescription; }
}
