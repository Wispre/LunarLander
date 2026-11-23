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

    private SelectableModUI selectableModUIHeld;

    public void HandleEquipButtonPress(RocketModSO mod, SelectableModUI selectableUI)
    {

        selectableModUIHeld = selectableUI;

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

        heldMod = null;
        selectableModSlotHeld.ShowEquippingSuccess();
        selectableModSlotHeld = null;
    }

    public void RemoveHighlight(EquipModButtonState state)
    {
        this.heldMod = null;
        selectableModSlotHeld.RemoveHighlight(state);
        selectableModSlotHeld = null;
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

    public void EquipMod()
    {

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
        SetupEquippedPerkSlots();
    }

    private void ModGotEquipped(RocketModSO mod)
    {
        foreach(SelectableModUI modUI in selectableMods)
        {
            modUI.UpdateVisuals(true, mod);
        }
    }

    private void ModGotUnequipped(RocketModSO mod)
    {
        foreach (SelectableModUI modUI in selectableMods)
        {
            modUI.UpdateVisuals(false, mod);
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

    private void SetupEquippedPerkSlots()
    {//the ones on the equip slot RIGHT SIDE
        var perkCount = modManager.GetModList();

        foreach(EquippedSlotUI slot in equippedSlots)
        {
            slot.modManager = modManager;
        }
    }
}