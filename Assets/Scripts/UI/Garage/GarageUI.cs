using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;

public class GarageUI : MonoBehaviour
{
    [SerializeField] private RocketModManager modManager;
    [SerializeField] private GameObject modSlotParentUI;

    [Header("Prefab")]
    [SerializeField] private SelectableModUI selectablePerkUIPrefab;

    [Header("Mod Info")]
    [SerializeField] private TMP_Text modName;
    [SerializeField] private TMP_Text modDescription;
    [SerializeField] private LocalizedString tempModText;

    [Header("EquippedSlotUI")]
    [SerializeField] private List<EquippedSlotUI> equippedSlots = new();

    private List<SelectableModUI> selectableModUIs = new();
    private Dictionary<RocketModSO, SelectableModUI> selectableModDictionary = new();
    private RocketModSO heldMod;
    private SelectableModUI heldSelectableModUI;

    public void HideUI()
    {
        HighlightEquipSlots(false);

        foreach (SelectableModUI selectable in selectableModUIs)
        {
            selectable.HideEquipButton();
        }

        heldMod = null;
        heldSelectableModUI.DeselectUI();
        heldSelectableModUI = null;
    }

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
            var selectableUI = selectableModDictionary[ui.mod];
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
            if (this.selectableModDictionary.ContainsKey(ui.mod))
            {
                modSelectable = this.selectableModDictionary[ui.mod];
                modSelectable.ShowAbleToEquip();
                modSelectable.UpdateVisuals(EquipModButtonVisual.Equip);
                modSelectable.UpdateVisuals(EquipModButtonVisual.Hide);
                ui.Unequip(ui.mod);
            }

            if(heldMod == null)
            {
                ShowTempModDetailText();
            }
        }
    }
    private void UnequipModRequest(RocketModSO mod, SelectableModUI ui)
    {
        if (this.modManager.Unequip(mod))
        {
            ui.ShowAbleToEquip();
            ui.UpdateVisuals(EquipModButtonVisual.Equip);
            HighlightEquipSlots(false);
            this.heldMod = null;

            EquippedSlotUI slot = GetSlotWithMod(mod);
            if (slot != null)
            {
                slot.Unequip(mod);
            }

            ShowTempModDetailText();
        }
    }

    private EquippedSlotUI GetSlotWithMod(RocketModSO mod)
    {
        for (int i = 0; i < equippedSlots.Count; i++)
        {
            if (equippedSlots[i].mod == mod)
            {
                return equippedSlots[i];
            }
        }

        return null;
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
        this.modName.text = mod.ModName.GetLocalizedString();
        this.modDescription.text = mod.GetTechnicalDescription().GetLocalizedString();
    }

    private void ShowTempModDetailText()
    {
        this.modName.text = tempModText.GetLocalizedString();
        this.modDescription.text = "";
    }

    private void CancelEquipping(SelectableModUI ui)
    {
        HighlightEquipSlots(false);

        Debug.Log($"canceling equipping   {ui.gameObject.name}");
        ShowTempModDetailText();
    }

    private void FillModContainer()
    {
        var modList = modManager.GetModList();
        selectableModDictionary.Clear();

        for (int i = 0; i < modManager.GetModList().Count; i++)
        {
            var prefab = Instantiate(selectablePerkUIPrefab, modSlotParentUI.transform);

            prefab.Setup(modList[i]);
            this.selectableModUIs.Add(prefab);
            this.selectableModDictionary.Add(prefab.Mod, prefab);
            prefab.OnEquipModRequest += ShowEquipSlotsAvailableVisual;
            prefab.OnUnequipModRequest += UnequipModRequest;
            prefab.OnCancelEquippingRequest += CancelEquippingVisual;
            prefab.OnDeselected += CancelEquipping;
            prefab.OnSelected += SaveSelectedModUI;
            prefab.OnRequestShowModDestails += ShowModDetails;
            prefab.name = "Selectable " + i;
        }
    }

    private void OnDestroy()
    {
        foreach (SelectableModUI ui in selectableModUIs)
        {
            ui.OnEquipModRequest -= ShowEquipSlotsAvailableVisual;
            ui.OnUnequipModRequest -= UnequipModRequest;
            ui.OnCancelEquippingRequest -= CancelEquippingVisual;
            ui.OnDeselected -= CancelEquipping;
            ui.OnSelected -= SaveSelectedModUI;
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

    private void CancelEquippingVisual(RocketModSO mod, SelectableModUI ui)
    {
        this.heldMod = null;
        ui.UpdateVisuals(EquipModButtonVisual.Equip);
        HighlightEquipSlots(false);
        ShowTempModDetailText();
    }
}