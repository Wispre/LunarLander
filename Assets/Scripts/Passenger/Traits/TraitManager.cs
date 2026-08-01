using System;
using System.Collections.Generic;
using UnityEngine;

public class TraitManager : MonoBehaviour
{
    public Action<Collision2D> OnShipCollided;
    public Action<int> OnShipTookDamage;

    public DemolitionistPerkSO DemolitionistDataSO;

    public List<ITipTrait> TipTraits { get; private set; } = new();

    public ITipTrait GetRandomTrait()
    {
        return TipTraits.GetRandom();
    }

    private void Awake()
    {
        DemolitionistTrait perk = new DemolitionistTrait();
        perk.AddSOData(DemolitionistDataSO);
        TipTraits.Add(perk);
    }
}