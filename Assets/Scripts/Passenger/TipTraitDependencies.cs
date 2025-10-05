using System;
using UnityEngine;

public class TipTraitDependencies : MonoBehaviour
{
    public Action<Collision2D> OnShipCollided;
    public Action<int> OnShipTookDamage;
}
