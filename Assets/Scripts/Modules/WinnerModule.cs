using System.Collections.Generic;
using UnityEngine;

public class WinnerModule : TimeModule
{
    [SerializeField] private float _chargeMultiplier = 3f;

    protected override void OnTick()
    {
        if (Building.Grid == null) return;

        foreach (var n in new List<BuildingInstance>(Building.Grid.Neighbours(Building.Cell)))
        {
            if (n.TryGetComponent(out WinnerModule _)) continue;
            n.TryCharge(_chargeMultiplier);
        }
    }
}