using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ResourceEffect : MonoBehaviour
{
    public static ResourceEffect Instance { get; private set; }

    [System.Serializable]
    public class Entry
    {
        public ResourceType Type;
        public GameObject Prefab;
        public RectTransform Target;
        public int AmountPerSpawn = 100;
    }

    [SerializeField] private Entry[] _entry;
    [SerializeField] private int _maxPerPay = 5;
    [SerializeField] private int _maxActive = 40;
    [SerializeField] private float _flyTime = 0.7f;
    [SerializeField] private float _delay = 0.05f;
    [SerializeField] private float _randomSpot = 0.4f;
    [SerializeField] private float _arcHeight = 1f;
    [SerializeField] private float _endScale = 0.4f;
    [SerializeField] private float _spin = 360f;

    private readonly Dictionary<ResourceType, Entry> _lookup = new();
    private Camera _cam;
    private int _active;

    private void Awake()
    {
        Instance = this;
        foreach(var e in _entry)
        {
            if(e.Type != null) _lookup[e.Type] = e;
        }
    }

    private void OnDestroy()
    {
        if(Instance == this) Instance = null;
    }

    public static void Play(ResourceType type, int amount, Vector3 worldPos)
    {
        if(Instance != null) Instance.Spawn(type, amount, worldPos);
    }

    private void Spawn(ResourceType type, int amount, Vector3 worldPos)
    {
        if (type == null || amount <= 0) return;
        if (!_lookup.TryGetValue(type, out var e) || e.Prefab == null || e.Target == null) return;
        if (_cam == null) _cam = Camera.main;
        if (_cam == null) return;

        int count = Mathf.Clamp(Mathf.CeilToInt(amount / (float)Mathf.Max(1, e.AmountPerSpawn)), 1, _maxPerPay);
        for (int i = 0; i < count; i++)
        {
            if (_active >= _maxActive) return;
            StartCoroutine(Fly(e, worldPos + Vector3.up * 0.5f, i * _delay));

        }
    }

    private IEnumerator Fly(Entry e , Vector3 origin, float delay)
    {
        _active++;
        if(delay > 0f) yield return new WaitForSeconds(delay);

        var model = Instantiate(e.Prefab);
        Prepare(model);

        Vector3 start = origin + Random.insideUnitSphere * _randomSpot;
        model.transform.position = start;
        Vector3 baseScale = model.transform.localScale;
        Vector3 axis = Random.onUnitSphere;

        float depth = Vector3.Dot(start - _cam.transform.position, _cam.transform.forward);

        float t = 0f;
        while (t < 1f)
        {
            if (model == null) { _active--; yield break; }

            t = Mathf.Min(1f, t + Time.deltaTime / _flyTime);
            float k = t * t;

            Vector3 screen = e.Target.position;
            Vector3 targetWorld = _cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, depth));

            Vector3 pos = Vector3.Lerp(start, targetWorld, k);
            pos += _cam.transform.up * (Mathf.Sin(k * Mathf.PI) * _arcHeight);

            model.transform.position = pos;
            model.transform.localScale = baseScale * Mathf.Lerp(1f, _endScale, k);
            model.transform.Rotate(axis, _spin * Time.deltaTime, Space.World);
            yield return null;
        }

        if (model != null) Destroy(model);
        _active--;
    }
    
    private static void Prepare(GameObject model)
    {
        foreach (var c in model.GetComponentsInChildren<Collider>()) c.enabled = false;
        foreach (var r in model.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
