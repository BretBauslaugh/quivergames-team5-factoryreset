using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.Experimental.Rendering;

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

    [Header("TestCamera")]
    [SerializeField] private bool _drawAboveUI = true;
    [SerializeField] private int _sortOrder = 50;

    private const float StudioSize = 5f;
    private const float StudioDepth = 5f;

    private readonly Dictionary<ResourceType, Entry> _lookup = new();
    private Camera _cam;
    private int _active;

    private Camera _studioCam;
    private RenderTexture _rt;
    private RawImage _view;
    private GameObject _canvasGO;
    private Vector3 _studioOrigin;
    private bool _studioReady;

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
        if (_rt != null) { _rt.Release(); Destroy(_rt); }
        if (_studioCam != null) Destroy(_studioCam.gameObject);
        if (_canvasGO != null) Destroy(_canvasGO);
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

        _studioReady = EnsureStudio();

        int count = Mathf.Clamp(Mathf.CeilToInt(amount / (float)Mathf.Max(1, e.AmountPerSpawn)), 1, _maxPerPay);
        for (int i = 0; i < count; i++)
        {
            if (_active >= _maxActive) return;
            StartCoroutine(Fly(e, worldPos + Vector3.up * 0.5f, i * _delay));

        }
    }

    private IEnumerator Fly(Entry e, Vector3 originWorld, float delay)
    {
        Begin();
        if (delay > 0f) yield return new WaitForSecondsRealtime(delay);
        if (_cam == null) { End(); yield break; }

        Vector3 originScreen = _cam.WorldToScreenPoint(originWorld);
        float depth = Mathf.Max(0.1f, originScreen.z);
        Vector2 start = (Vector2)originScreen + Random.insideUnitCircle * _randomSpot;

        bool studio = _studioReady;
        float sizeFix = studio ? StudioSize / MainSize(depth) : 1f;

        var model = Instantiate(e.Prefab);
        Prepare(model);
        Vector3 baseScale = model.transform.localScale;
        Vector3 axis = Random.onUnitSphere;

        float t = 0f;
        while (t < 1f)
        {
            if (model == null || e.Target == null) break;

            t = Mathf.Min(1f, t + Time.unscaledDeltaTime / _flyTime);
            float k = t * t;

            Vector2 target = e.Target.position;
            Vector2 p = Vector2.Lerp(start, target, k);
            p.y += Mathf.Sin(k * Mathf.PI) * _arcHeight;

            model.transform.position = studio
                ? StudioPoint(p)
                : _cam.ScreenToWorldPoint(new Vector3(p.x, p.y, depth));
            model.transform.localScale = baseScale * (sizeFix * Mathf.Lerp(1f, _endScale, k));
            model.transform.Rotate(axis, _spin * Time.unscaledDeltaTime, Space.World);
            yield return null;
        }

        if (model != null) Destroy(model);
        End();
    }

    // separate camera

    private bool EnsureStudio()
    {
        if (!_drawAboveUI) return false;

        if (_studioCam == null)
        {
            _studioOrigin = _cam.transform.position + Vector3.up * (_cam.farClipPlane * 3f + 1000f);

            var camGO = new GameObject("ResourceFlyCamera");
            camGO.transform.position = _studioOrigin;
            _studioCam = camGO.AddComponent<Camera>();

            _studioCam.orthographic = true;
            _studioCam.orthographicSize = StudioSize;
            _studioCam.nearClipPlane = 0.1f;
            _studioCam.farClipPlane = StudioDepth + 10f;
            _studioCam.clearFlags = CameraClearFlags.SolidColor;
            _studioCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            _studioCam.allowHDR = false;
            _studioCam.allowMSAA = false;
            _studioCam.enabled = false;

            var urpCamData = _studioCam.GetUniversalAdditionalCameraData();
            urpCamData.renderPostProcessing = false;
            urpCamData.volumeLayerMask = 0;
            urpCamData.SetRenderer(1);

            _canvasGO = new GameObject("ResourceFlyCanvas", typeof(Canvas));
            var canvas = _canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = _sortOrder;

            var viewGO = new GameObject("View", typeof(RectTransform), typeof(RawImage));
            viewGO.transform.SetParent(_canvasGO.transform, false);
            var rect = (RectTransform)viewGO.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            _view = viewGO.GetComponent<RawImage>();
            _view.raycastTarget = false;

            _canvasGO.SetActive(false);
        }

        if (_rt == null || _rt.width != Screen.width || _rt.height != Screen.height)
        {
            if (_rt != null) { _studioCam.targetTexture = null; _rt.Release(); Destroy(_rt); }
            _rt = new RenderTexture(Screen.width, Screen.height, 24, GraphicsFormat.R8G8B8A8_UNorm);
            _rt.Create();

            _studioCam.targetTexture = _rt;
            _view.texture = _rt;
        }
        return true;
    }

    private Vector3 StudioPoint(Vector2 pixel)
    {
        float unitsPerPixel = 2f * StudioSize / _rt.height;
        float x = (pixel.x - _rt.width * 0.5f) * unitsPerPixel;
        float y = (pixel.y - _rt.height * 0.5f) * unitsPerPixel;
        return _studioOrigin + new Vector3(x, y, StudioDepth);
    }

    private float MainSize(float depth)
    {
        return _cam.orthographic
            ? _cam.orthographicSize
            : depth * Mathf.Tan(_cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
    }

    private void Begin() { _active++; Refresh(); }
    private void End() { _active = Mathf.Max(0, _active - 1); Refresh(); }

    private void Refresh()
    {
        bool show = _active > 0 && _studioCam != null;
        if (_canvasGO != null && _canvasGO.activeSelf != show) _canvasGO.SetActive(show);
        if (_studioCam != null) _studioCam.enabled = show;
    }

    private static void Prepare(GameObject model)
    {
        foreach (var c in model.GetComponentsInChildren<Collider>()) c.enabled = false;
        foreach (var r in model.GetComponentsInChildren<Renderer>())
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
    }
}
