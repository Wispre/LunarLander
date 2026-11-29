using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GarageUI : MonoBehaviour
{
    [SerializeField] private RocketModManager modManager;
    [SerializeField] private GameObject modSlotParentUI;

    [Header("Prefab")]
    [SerializeField] private SelectableModUI selectablePerkUIPrefab;

    [Header("Mod Info")]
    [SerializeField] private TMP_Text modName;
    [SerializeField] private TMP_Text modDescription;

    [Header("EquippedSlotUI")]
    [SerializeField] private List<EquippedSlotUI> equippedSlots = new();

    private List<SelectableModUI> selectableModUIs = new();
    private Dictionary<RocketModSO, SelectableModUI> modDictionary = new();
    private RocketModSO heldMod;
    private SelectableModUI heldSelectableModUI;

    private void Start()
    {
        FillModContainer();
    }

    private void OnEnable()
    {
        SelectableModUI.OnSelectableModUISelected += CancelEquipping;
        SubScribeToSlotEvents();
    }

    private void OnDisable()
    {
        SelectableModUI.OnSelectableModUISelected -= CancelEquipping;
        UnsubscribeToSlotEvents();
    }

    private void EquipModRequest(EquippedSlotUI ui)
    {
        if (ui.mod != null)
        {
            var selectableUI = modDictionary[ui.mod];
            UnequipModRequest(ui);
            selectableUI.UpdateVisuals(EquipModButtonVisual.Hide);
        }

        if (this.modManager.Equip(heldMod))
        {
            ui.Equip(heldMod);
            HighlightEquipSlots(false);
            this.heldSelectableModUI.UpdateVisuals(EquipModButtonVisual.Unequip);
        }
    }

    private void UnequipModRequest(EquippedSlotUI ui)
    {
        SelectableModUI modSelectable;

        if (this.modManager.Unequip(ui.mod))
        {
            if (this.modDictionary.ContainsKey(ui.mod))
            {
                modSelectable = this.modDictionary[ui.mod];
                modSelectable.ShowAbleToEquip();
                modSelectable.UpdateVisuals(EquipModButtonVisual.Equip);
                HighlightEquipSlots(false);
                ui.Unequip(ui.mod);
            }
        }
    }

    private void SaveSelectedModUI(SelectableModUI ui)
    {
        this.heldSelectableModUI = ui;
    }

    private void HighlightEquipSlots(bool allow)
    {
        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.Highlight(allow);
        }
    }

    private void ShowModDetails(RocketModSO mod)
    {
        this.modName.text = mod.ModName;
        this.modDescription.text = mod.TechnicalDescription;
    }

    private void CancelEquipping(SelectableModUI ui)
    {
        HighlightEquipSlots(false);
    }

    private void FillModContainer()
    {
        var modList = modManager.GetModList();
        modDictionary.Clear();

        for (int i = 0; i < modManager.GetModList().Count; i++)
        {
            var prefab = Instantiate(selectablePerkUIPrefab);

            prefab.transform.SetParent(modSlotParentUI.transform);
            prefab.Setup(modList[i]);
            this.selectableModUIs.Add(prefab);
            this.modDictionary.Add(prefab.Mod, prefab);
            prefab.OnEquipModRequest += ShowEquipSlotsAvailableVisual;
            prefab.OnUnequipModRequest += RemoveEquipSlotsAvailableVisual;
            prefab.OnCancelEquippingRequest += CancelEquippingVisual;
            prefab.OnSelected += SaveSelectedModUI;
            prefab.OnDeselected += CancelEquipping;
            prefab.OnRequestShowModDestails += ShowModDetails;
            prefab.name = "Selectable " + i;
        }
    }

    private void OnDestroy()
    {
        foreach (SelectableModUI ui in selectableModUIs)
        {
            ui.OnEquipModRequest -= ShowEquipSlotsAvailableVisual;
            ui.OnUnequipModRequest -= RemoveEquipSlotsAvailableVisual;
            ui.OnCancelEquippingRequest -= CancelEquippingVisual;
            ui.OnSelected -= SaveSelectedModUI;
            ui.OnDeselected -= CancelEquipping;
            ui.OnRequestShowModDestails -= ShowModDetails;
        }
    }

    private void SubScribeToSlotEvents()
    {
        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.OnRequestShowModDetails += ShowModDetails;
            slot.OnRequestEquip += EquipModRequest;
            slot.OnRequestUnequip += UnequipModRequest;
        }
    }

    private void UnsubscribeToSlotEvents()
    {
        foreach (EquippedSlotUI slot in equippedSlots)
        {
            slot.OnRequestShowModDetails -= ShowModDetails;
            slot.OnRequestEquip -= EquipModRequest;
            slot.OnRequestUnequip -= UnequipModRequest;
        }
    }

    private void ShowEquipSlotsAvailableVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = mod;
        ui.UpdateVisuals(EquipModButtonVisual.Held);
        HighlightEquipSlots(true);
    }

    private void RemoveEquipSlotsAvailableVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = null;
        ui.UpdateVisuals(EquipModButtonVisual.Unequip);
        HighlightEquipSlots(false);
    }

    private void CancelEquippingVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = null;
        ui.UpdateVisuals(EquipModButtonVisual.Equip);
        HighlightEquipSlots(false);
    }
}