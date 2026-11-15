using UnityEngine;
using System.Collections.Generic;

public class GarageUI : MonoBehaviour
{
    [SerializeField] private Rocket rocket;
    [SerializeField] private GameObject perkSlotParentUI;
    [Header("To Instantiate")]
    [SerializeField] private SelectablePerkUI selectablePerkUIPrefab;

    private List<SelectablePerkUI> perkContainerUI = new();
    private List<RocketPerk> perks;

    private void Awake()
    {
        perks = GeneratePerks();
        FillPerkContainer();
    }

    private List<RocketPerk> GeneratePerks()
    {
        List<RocketPerk> list = new();
        RocketPerk perk;

        perk = new FuelPerk(10f);
        list.Add(perk);

        perk = new ThrusterForcePerk(2f);
        list.Add(perk);

        return list;
    }

    private void FillPerkContainer()
    {
        for(int i = 0; i < perks.Count; i++)
        {

        }
    }
}