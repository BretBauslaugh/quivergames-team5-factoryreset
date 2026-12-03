using UnityEngine;

public class LineModule : MonoBehaviour, IAreaModifier
{
    [SerializeField] private float _multiplier = 1.5f;
    [SerializeField] private bool _affectRow = true;
    [SerializeField] private bool _affectColumn = true;

    private BuildingInstance _building;
    void Awake() => _building = GetComponent<BuildingInstance>();

    public float MultiplierFor(BuildingInstance producer)
    {
        if (_building == null || _building.Grid == null || producer == _building) return 1f;

        float m = 1f;
        var grid = _building.Grid;

        if (_affectRow && producer.Cell.z == _building.Cell.z && grid.IsLineFull(LineAxis.Row, producer.Cell.z)
            && IsFirstLine(LineAxis.Row, producer.Cell.z, producer))
            m *= _multiplier;

        if (_affectColumn && producer.Cell.x == _building.Cell.x && grid.IsLineFull(LineAxis.Column, producer.Cell.x)
            && IsFirstLine(LineAxis.Column, producer.Cell.x, producer))
            m *= _multiplier;

        return m;
    }

    private bool IsFirstLine(LineAxis axis, int index, BuildingInstance producer)
    {
        foreach (var b in _building.Grid.Line(axis, index))
            if (b != producer && b.TryGetComponent(out LineModule l)) return l == this;
        return false;
    }
}