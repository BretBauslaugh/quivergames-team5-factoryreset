using UnityEngine;

public interface IPayoutListener { void OnBoostedPayout(); }

public class StonksModule : MonoBehaviour, IDirectionalEnhancer, IPayoutListener, IOutcomeListener
{
    [SerializeField] private float _growth = 0.10f;
    [SerializeField] private float _maxMultiplier = 10f;
    [SerializeField] private GameObject _wreckagePrefab;

    private BuildingInstance _building;
    private BuildingInstance _target;
    private int _payouts;
    private bool _exploded;

    void Awake() => _building = GetComponent<BuildingInstance>();

    private Vector3Int FrontCell()
    {
        Vector3 f = transform.forward;
        Vector3Int d = Mathf.Abs(f.x) > Mathf.Abs(f.z)
            ? new Vector3Int(f.x > 0 ? 1 : -1, 0, 0)
            : new Vector3Int(0, 0, f.z > 0 ? 1 : -1);
        return _building.Cell + d;
    }

    public float MultiplierFor(Vector3Int payerCell)
    {
        if (_exploded || _building == null || _building.Grid == null) return 1f;
        if (payerCell != FrontCell()) return 1f;

        if (_building.Grid.TryGet(payerCell, out var t) && t != _target)
        {
            _target = t;
            _payouts = 0;
        }
        return Mathf.Min(1f + _growth * (_payouts + 1), _maxMultiplier);
    }

    public void OnBoostedPayout() => _payouts++;

    public void OnNeighborSuccess() { }

    public void OnNeighborFailure(BuildingInstance source)
    {
        if (_exploded || source != _target) return;
        _exploded = true;
        if (_wreckagePrefab != null && _building.Grid != null)
        {
            var w = Instantiate(_wreckagePrefab, transform.position, transform.rotation);
            if (w.TryGetComponent(out BuildingInstance wb)) wb.Init(_building.Grid, _building.Cell);
        }
        Destroy(gameObject);
    }
}