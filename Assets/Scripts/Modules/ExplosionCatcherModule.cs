using UnityEngine;

public class ExplosionCatcherModule : MonoBehaviour
{
    private BuildingInstance _building;
    private EventSettings _event;
    private UISettings _uiData;
    private SfxSettings _sfx;

    private bool _invoked;
    private void Start()
    {
        if (gameObject.layer == LayerMask.NameToLayer("Preview"))
        {
            enabled = false;             
            return;
        }

        _building = GetComponent<BuildingInstance>();
        _event = _building.Data.Event;
        _uiData = _building.Data.UI;
        _sfx = _building.Data.Sfx;

        BuildingInstance.ModuleExploded += OnModuleExploded;
        _invoked = true;
    }

    private void OnDestroy()
    {
        if (_invoked) BuildingInstance.ModuleExploded -= OnModuleExploded;
    }

    private void OnModuleExploded(BuildingInstance exploded)
    {
        if (exploded == _building || _building.Grid == null) return;
        Vector3Int d = exploded.Cell - _building.Cell;
        if (Mathf.Abs(d.x) + Mathf.Abs(d.z) != 1) return;

        int coinCost = 0;
        foreach (var c in exploded.Data.Cost)
            if (c.Type == _event.LookAtResource) coinCost += c.Amount;
        if (coinCost <= 0) return;

        foreach (var r in _event.Reward)
        {
            _building.PayOut(r.Type, r.Amount * coinCost);
            
        }
        _building.CountProduction();

    }


}
