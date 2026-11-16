using TMPro;
using UnityEngine;

public class EquippedSlotUI : MonoBehaviour
{
    public Rocket PerkHolder { get; set; }
    public IRocketPerk perk { get; private set; }

    [SerializeField] private TMP_Text perkName;
    [SerializeField] private TMP_Text perkDescription;

    public IRocketPerk Equip(IRocketPerk perk)
    {
        var previousPerk = this.perk;
        this.perk = perk;
        RemoveHighlight();
        PerkHolder.EquipPerk(perk);


        return previousPerk;
    }

    public IRocketPerk Unequip()
    {
        var previousPerk = this.perk;
        this.perk = null;
        PerkHolder.UnequipPerk(previousPerk);

        return previousPerk;
    }

    public void Highlight()
    {
        //To Show this is an available slot to equip perk
    }

    public void RemoveHighlight()
    {
        //Once equipped or unequipped, removed highlight
    }
}
