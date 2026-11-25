using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class GarageUI : MonoBehaviour
{
    public RocketModSO heldMod {  get; private set; }

    [SerializeField] private RocketModManager modManager;
    [SerializeField] private GameObject perkSlotParentUI;

    [Header("Prefab")]
    [SerializeField] private SelectableModUI selectablePerkUIPrefab;

    [Header("Mod Info")]
    [SerializeField] private TMP_Text modName;
    [SerializeField] private TMP_Text modDescription;

    [Header("EquippedSlotUI")]
    [SerializeField] private List<EquippedSlotUI> equippedSlots = new();

    private List<SelectableModUI> selectableMods = new();
    private SelectableModUI selectableModSlotHeld;

    public void HandleEquipButtonPress(RocketModSO mod, SelectableModUI selectableUI)
    {
        switch (selectableUI.state)
        {
            case EquipModButtonState.Equip:
                StartEquippingProcess(mod, selectableUI);
                break;

            case EquipModButtonState.Held:
                CancelEquipping(selectableUI);
                break;

            case EquipModButtonState.Unequip:
                UnequipMod(mod, selectableUI);
                break;

            default:
                break;
        }
    }

    public void ModGotEquipped()
    {
        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.AllowEquippingMod(false);
        }

        modManager.Equip(heldMod);
        heldMod = null;
        selectableModSlotHeld.ShowUnequip();
    }

    public void ModGotUnequipped(RocketModSO mod)
    {
        modManager.Unequip(heldMod);

        for(int i = 0; i < selectableMods.Count; i++)
        {
            if (selectableMods[i].Mod == mod)
            {
                selectableMods[i].UpdateVisuals(false, mod);
                modManager.Unequip(mod);
                break;
            }
        }
    }

    public void RemoveHighlight(EquipModButtonState state)
    {
        this.heldMod = null;
        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.AllowEquippingMod(false);
        }
    }

    public void ShowModDescription(RocketModSO mod)
    {
        modName.text = mod.ModName;
        modDescription.text = mod.TechnicalDescription;
    }

    private void StartEquippingProcess(RocketModSO mod, SelectableModUI selectableUI)
    {
        this.heldMod = mod;
        this.selectableModSlotHeld = selectableUI;
        this.selectableModSlotHeld.ShowEquippingStarted();

        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.AllowEquippingMod(true);
        }
    }

    private void CancelEquipping(SelectableModUI selectableUI)
    {

    }

    private void UnequipMod(RocketModSO mod, SelectableModUI selectableUI)
    {

    }

    private void Start()
    {
        FillPerkContainer();
    }

    private void ModGotEquipped(RocketModSO mod)
    {
        foreach(SelectableModUI modUI in selectableMods)
        {
            modUI.UpdateVisuals(true, mod);
        }
    }

    private void FillPerkContainer()
    {
        var modList = modManager.GetModList();

        for(int i = 0; i < modManager.GetModList().Count; i++)
        {
            var prefab = Instantiate(selectablePerkUIPrefab);
            prefab.transform.SetParent(perkSlotParentUI.transform);
            prefab.SetupVisual(modList[i]);
            prefab.garageUI = this;
            selectableMods.Add(prefab);
        }
    }

    private void OnEnable()
    {
        modManager.OnModEquipped += ModGotEquipped;
        modManager.OnModUnequipped += ModGotUnequipped;
    }

    private void OnDisable()
    {
        modManager.OnModEquipped -= ModGotEquipped;
        modManager.OnModUnequipped -= ModGotUnequipped;
    }
}