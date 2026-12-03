using System.Collections.Generic;
using UnityEngine;

public enum LineAxis { Row, Column }

public interface IAreaModifier { float MultiplierFor(BuildingInstance producer); }

public class BuildingGrid : MonoBehaviour
{
    [SerializeField] private Grid _grid;
    [SerializeField] private Collider _floor;

    private readonly Dictionary<Vector3Int, BuildingInstance> _cells = new();
    private readonly Dictionary<BuildingInstance, IAreaModifier> _modifiers = new();
    private static readonly Vector3Int[] Dirs = { new(1, 0, 0), new(-1, 0, 0), new(0, 0, 1), new(0, 0, -1) };

    private Vector2Int _min, _max;
    private bool _boundsReady;
    private void EnsureBounds()
    {
        if (_boundsReady) return;
        var b = _floor.bounds;
        var inset = new Vector3(0.01f, 0f, 0.01f);
        var lo = ToCell(b.min + inset);
        var hi = ToCell(b.max - inset);
        _min = new Vector2Int(lo.x, lo.z);
        _max = new Vector2Int(hi.x, hi.z);
        _boundsReady = true;
    }

    public Vector3Int ToCell(Vector3 world)
    {
        var c = _grid.WorldToCell(world);
        c.y = 0;
        return c;
    }

    public IEnumerable<Vector3Int> LineCells(LineAxis axis, int index)
    {
        EnsureBounds();
        if (axis == LineAxis.Row)
        {
            if (index < _min.y || index > _max.y) yield break;
            for (int x = _min.x; x <= _max.x; x++) yield return new Vector3Int(x, 0, index);
        }
        else
        {
            if (index < _min.x || index > _max.x) yield break;
            for (int z = _min.y; z <= _max.y; z++) yield return new Vector3Int(index, 0, z);
        }
    }

    public bool IsLineFull(LineAxis axis, int index)
    {
        bool any = false;
        foreach (var c in LineCells(axis, index))
        {
            any = true;
            if (!_cells.ContainsKey(c)) return false;
        }
        return any;
    }

    public IEnumerable<BuildingInstance> Line(LineAxis axis, int index)
    {
        foreach (var c in LineCells(axis, index))
            if (_cells.TryGetValue(c, out var b)) yield return b;
    }

    public float AreaMultiplier(BuildingInstance producer)
    {
        float mult = 1f;
        foreach (var m in _modifiers.Values) mult *= m.MultiplierFor(producer);
        return mult;
    }

    public List<BuildingInstance> AllBuildings() => new List<BuildingInstance>(_cells.Values);
    public bool IsFree(Vector3Int c) => !_cells.ContainsKey(c);
    public bool TryGet(Vector3Int c, out BuildingInstance b) => _cells.TryGetValue(c, out b);

    public void Register(BuildingInstance b, Vector3Int c)
    {
        _cells[c] = b;
        if (b.TryGetComponent(out IAreaModifier m)) _modifiers[b] = m;
    }

    public void Unregister(BuildingInstance b)
    {
        _modifiers.Remove(b);
        if (_cells.TryGetValue(b.Cell, out var cur) && cur == b) _cells.Remove(b.Cell);
    }

    public IEnumerable<BuildingInstance> Neighbours(Vector3Int c)
    {
        foreach (var d in Dirs)
            if (_cells.TryGetValue(c + d, out var b)) yield return b;
    }
}