using UnityEngine;
using System.Collections.Generic;

public class GarageUI : MonoBehaviour
{
    [SerializeField] private RocketModManager modManager;
    [SerializeField] private GameObject perkSlotParentUI;
    [Header("To Instantiate")]
    [SerializeField] private SelectablePerkUI selectablePerkUIPrefab;
    [Header("EquippedSlotUI")]
    [SerializeField] private List<EquippedSlotUI> equippedSlots = new();

    private List<SelectablePerkUI> perkContainerUI = new();
    private List<IRocketPerk> perks;


    private void Awake()
    {
        perks = GeneratePerks();
        SetupEquippedPerkSlots();
        FillPerkContainer();
    }

    private void SetupEquippedPerkSlots()
    {
        foreach(EquippedSlotUI slot in equippedSlots)
        {
            slot.modManager = modManager;
        }
    }

    private List<IRocketPerk> GeneratePerks()
    {
        List<IRocketPerk> list = new();
        IRocketPerk perk;

        perk = new FuelMod(10f);
        list.Add(perk);

        perk = new ThrusterForceMod(2f);
        list.Add(perk);

        return list;
    }

    private void FillPerkContainer()
    {
        for(int i = 0; i < perks.Count; i++)
        {
            var prefab = Instantiate(selectablePerkUIPrefab);
            prefab.transform.SetParent(perkSlotParentUI.transform);
        }
    }
}