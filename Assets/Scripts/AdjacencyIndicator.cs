using System.Collections.Generic;
using UnityEngine;

public class AdjacencyIndicator : MonoBehaviour
{
    public enum Pattern { AllOut, FrontOut, FrontIn, ThreeInOneOut, SidesOut, SidesIn }

    [SerializeField] private Pattern _pattern = Pattern.AllOut;
    [SerializeField] private bool _worldAligned = false;
    [SerializeField] private Color _outColor = new Color(0.2f, 0.6f, 1f, 0.9f);
    [SerializeField] private Color _inColor = new Color(1f, 0.8f, 0.2f, 0.9f);
    [SerializeField] private float _cellSize = 1f;
    [SerializeField] private float _arrowScale = 7f;
    [SerializeField] private float _distance = 4f;
    [SerializeField] private float _height = 0.5f;
    [SerializeField] private float _bobAmount = 0.06f;
    [SerializeField] private Material _material;
    private Transform _root;
    private bool _requested;

    private struct Arrow { public Transform T; public Vector3 Base; public Vector3 Facing; }
    private readonly List<Arrow> _arrows = new();
    private Material _outMat, _inMat;

    void Start()
    {
        _root = new GameObject("Indicators").transform;
        _root.SetParent(transform, false);
        _root.gameObject.layer = gameObject.layer;

        Material src = _material != null ? _material : new Material(Shader.Find("Sprites/Default"));
        _outMat = new Material(src) { color = _outColor };
        _inMat = new Material(src) { color = _inColor };

        Mesh mesh = BuildArrowMesh();
        Vector3[] dirs = { Vector3.forward, Vector3.right, Vector3.back, Vector3.left };

        for (int i = 0; i < 4; i++)
        {
            bool front = i == 0;
            bool side = i == 1 || i == 3;
            int kind = _pattern switch // 1 = arrow out, -1 = arrow in, 0 = none
            {
                Pattern.AllOut => 1,
                Pattern.FrontOut => front ? 1 : 0,
                Pattern.FrontIn => front ? -1 : 0,
                Pattern.SidesOut => side ? 1 : 0,
                Pattern.SidesIn => side ? -1 : 0,
                _ => front ? 1 : -1,
            };
            if (kind != 0) Spawn(mesh, dirs[i], kind > 0);
        }

        bool isGhost = gameObject.layer == LayerMask.NameToLayer("Preview");
        _root.gameObject.SetActive(isGhost || _requested);
    }

    private void Spawn(Mesh mesh, Vector3 dir, bool outward)
    {
        var go = new GameObject(outward ? "Indicator_Out" : "Indicator_In");
        go.layer = gameObject.layer;
        go.transform.SetParent(_root, false);

        Vector3 facing = outward ? dir : -dir;
        Vector3 basePos = dir * (_cellSize * _distance) + Vector3.up * _height;
        go.transform.localPosition = basePos;
        go.transform.localRotation = Quaternion.LookRotation(facing);
        go.transform.localScale = Vector3.one * _arrowScale;

        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = outward ? _outMat : _inMat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        _arrows.Add(new Arrow { T = go.transform, Base = basePos, Facing = facing });
    }

    void Update()
    {
        if (_worldAligned && _root != null) _root.rotation = Quaternion.identity;
        float k = (Mathf.Sin(Time.time * 3f) + 1f) * 0.5f * _bobAmount;
        foreach (var a in _arrows)
            if (a.T != null) a.T.localPosition = a.Base + a.Facing * k;
    }

    void OnDestroy()
    {
        if (_outMat) Destroy(_outMat);
        if (_inMat) Destroy(_inMat);
    }

    public void SetVisible(bool v)
    {
        _requested = v;
        if (_root != null) _root.gameObject.SetActive(v);
    }

    private static Mesh BuildArrowMesh()
    {
        const float w = 0.06f;
        var m = new Mesh { name = "Arrow" };
        m.vertices = new[]
        {
            new Vector3(-w, 0, -0.15f), new Vector3(-w, 0, 0.05f),
            new Vector3( w, 0,  0.05f), new Vector3( w, 0, -0.15f),
            new Vector3(-0.16f, 0, 0.05f), new Vector3(0, 0, 0.28f), new Vector3(0.16f, 0, 0.05f),
        };
        m.triangles = new[] { 0, 1, 2, 0, 2, 3, 4, 5, 6 };
        m.RecalculateNormals();
        return m;
    }
}