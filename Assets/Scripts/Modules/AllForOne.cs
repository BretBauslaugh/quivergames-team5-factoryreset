using UnityEngine;

public interface IDirectionalEnhancer { float MultiplierFor(Vector3Int targetCell); }

public class AllForOne : MonoBehaviour, IDirectionalEnhancer
{
    [SerializeField] private float _penalty = 0.5f;
    [SerializeField] private float _bonus = 3f;

    private static readonly Vector3Int[] Dirs =
        { new(1, 0, 0), new(-1, 0, 0), new(0, 0, 1), new(0, 0, -1) };

    private BuildingInstance _building;
    void Awake() => _building = GetComponent<BuildingInstance>();

    private Vector3Int FrontDir()
    {
        Vector3 f = transform.forward;
        return Mathf.Abs(f.x) > Mathf.Abs(f.z)
            ? new Vector3Int(f.x > 0 ? 1 : -1, 0, 0)
            : new Vector3Int(0, 0, f.z > 0 ? 1 : -1);
    }

    public float MultiplierFor(Vector3Int targetCell)
    {
        if (_building == null || _building.Grid == null) return 1f;

        foreach (var d in Dirs)
            if (_building.Grid.IsFree(_building.Cell + d)) return 1f;

        return (targetCell - _building.Cell) == FrontDir() ? _bonus : _penalty;
    }
}