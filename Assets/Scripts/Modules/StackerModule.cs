using System.Collections.Generic;
using UnityEngine;

public class StackerModule : MonoBehaviour
{
    [SerializeField] private ResourceType _canister;
    [SerializeField] private int _baseAmount = 20;
    [SerializeField] private int _stackMultiplier = 2;

    private static readonly HashSet<StackerModule> _chain = new();
    private BuildingInstance _building;

    void Awake() => _building = GetComponent<BuildingInstance>();

    public Vector3Int SourceCell
    {
        get
        {
            Vector3 f = transform.forward;
            Vector3Int d = Mathf.Abs(f.x) > Mathf.Abs(f.z)
                ? new Vector3Int(f.x > 0 ? 1 : -1, 0, 0)
                : new Vector3Int(0, 0, f.z > 0 ? 1 : -1);
            return _building.Cell + d;
        }
    }

    public void OnSourceProduced(BuildingInstance source, int sourceAmount)
    {
        if (_building == null || _building.Grid == null) return;
        if (!_chain.Add(this)) return;

        try
        {
            long next = source.TryGetComponent(out StackerModule _) ? (long)sourceAmount * _stackMultiplier : _baseAmount;
            int amount = (int)System.Math.Min(next, Resource.maxAmount);
            _building.PayOut(_canister, amount);
        }
        finally { _chain.Remove(this); }
    }
}