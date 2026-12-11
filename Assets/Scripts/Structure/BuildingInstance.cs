using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public  class BuildingInstance : MonoBehaviour
{
    [SerializeField] private Structure _data;
    [SerializeField] private Resource _resources;
    [SerializeField] private ResourceType _coinResource;

    public Structure Data => _data;
    public BuildingGrid Grid => _grid;
    public Vector3Int Cell { get; private set; }
    private Outline _outline;
    private BuildingGrid _grid;
    bool hovered, selected;

    private int _produceCount;
    private static FloatingText _popupPrefab;
    private static GameObject _wreckagePrefab;
    private float _chargeMult = 1f;
    private bool _exploded;
    private AdjacencyIndicator _indicator;

    private readonly List<MonoBehaviour> _sleeping = new();
    private void OnEnable() => DayNight.NightChanged += OnNightChanged;
    private void OnDisable() => DayNight.NightChanged -= OnNightChanged;

    public bool Charged { get; private set; }
    public static event System.Action<BuildingInstance> ModuleExploded;


    protected virtual string ExtraInfo => "";
    protected virtual void Start()
    {
        if(gameObject.layer == LayerMask.NameToLayer("Preview")) return;
        //PrintCurrentInfo();
        if (DayNight.IsNight) Sleep();

    }

    void Awake()
    {
        _outline = gameObject.AddComponent<Outline>();
        _outline.OutlineMode = Outline.Mode.OutlineAll;
        _outline.OutlineWidth = 4f;
        _outline.enabled = false;
        _indicator = GetComponent<AdjacencyIndicator>();
        FixQTERaycast();
        TriggerButtonOnPress();
    }

    private void TriggerButtonOnPress()
    {
        foreach(var b in GetComponentsInChildren<Button>(true))
        {
            if (b.GetComponent<PressOnDown>() != null) continue;
            b.gameObject.AddComponent<PressOnDown>();
            b.enabled = false;
        }
    }

    private void FixQTERaycast()
    {
        var keep = new HashSet<Graphic>();
        foreach (var s in GetComponentsInChildren<Selectable>(true))
        {
            if (s.targetGraphic != null) keep.Add(s.targetGraphic);
            var own = s.GetComponent<Graphic>();
            if (own != null) keep.Add(own);
        }
        foreach (var g in GetComponentsInChildren<Graphic>(true))
            if (!keep.Contains(g) && g.GetComponent<IEventSystemHandler>() == null)
                g.raycastTarget = false;
    }

    private void OnNightChanged(bool night)
    {
        if (night)
        {
            Debug.Log("its night");
            Sleep();
        }
        else
        {
            Debug.Log("is day");
            WakeUp();
        }
    }

    private void Sleep()
    {
        foreach (var s in GetComponents<MonoBehaviour>())
        {
            if (s == this || s is Outline || s is AdjacencyIndicator || !s.enabled) continue;
            s.enabled = false;
            _sleeping.Add(s);
        }
    }

    private void WakeUp()
    {
        foreach (var s in _sleeping) if (s != null) s.enabled = true;
        _sleeping.Clear();
        Refresh();
    }


    public void SetHovered(bool v)
    {
        hovered = v;
        Refresh();
        if (v) 
        { 
            DisplayDescription();
        }
        else
        {
            HideDescription();
        }
    }

    public void SetSelected(bool v)
    {
        selected = v;
        Refresh();
    }

    void Refresh()
    {
        if (_outline == null) return;
        _outline.enabled = selected || hovered;
        _outline.OutlineColor = selected ? Color.green : Color.yellow;
        if (_indicator != null) _indicator.SetVisible(selected || hovered);
    }

    public void Init(BuildingGrid grid, Vector3Int cell)
    {
        _grid = grid;
        Cell = cell;
        grid.Register(this, Cell);
    }

    private void OnDestroy()
    {
        if(_grid != null)
        {
            _grid.Unregister(this);
        }
    }

    public float ProductionMultiplier()
    {
        float mult = 1f;
        if (_grid == null) return mult;
        foreach (var n in _grid.Neighbours(Cell))
        {
            if (n.TryGetComponent(out IEnhancer e)) mult *= e.Multiplier;
        }
        return mult;
    }

    public float PeriodMultiplier()
    {
        float mult = 1f;
        if (_grid == null) return mult;
        foreach (var n in _grid.Neighbours(Cell))
        {
            if(n.Cell.z != Cell.z) continue;
            if (n.TryGetComponent(out ITimeSkip t)) mult *= t.TimeMultiplier;
        }
        return mult;
    }

    public void PayOut(ResourceType type, int amount)
    {
        if (type == null) return;
        if(_exploded) return;
        int paid = amount;
        System.Collections.Generic.List<IPayoutListener> boosted = null;

        if (type.Enhanceable && _grid != null)
        {
            float flat = 0f, mult = 1f;
            foreach (var n in _grid.Neighbours(Cell))
            {
                if (n.TryGetComponent(out IFlatEnhancer f)) flat += f.FlatBonus;
                if (n.TryGetComponent(out IEnhancer e))
                {
                    mult *= e.Multiplier;
                    if (n.TryGetComponent(out IPayoutListener l)) (boosted ??= new()).Add(l);
                }
                if (n.TryGetComponent(out IDirectionalEnhancer dir))
                {
                    float m = dir.MultiplierFor(Cell);
                    mult *= m;
                    if (m > 1f && n.TryGetComponent(out IPayoutListener pl)) (boosted ??= new()).Add(pl);
                }
            }

            mult *= _grid.AreaMultiplier(this);
            if (Charged) { mult *= _chargeMult; Charged = false; }
            double raw = ((double)amount + flat) * mult;
            paid = (int)System.Math.Clamp(System.Math.Round(raw), 0.0, Resource.maxAmount);
        }

        _resources.Add(type, paid);
        ShowPopup(type, paid);
        if (type.Enhanceable) NotifyStackers(amount);

        if (boosted != null)
            foreach (var l in boosted) l.OnBoostedPayout();

        ResourceEffect.Play(type, paid, transform.position);
    }

    public void PayOut(ResourceAmount[] rewards)
    {
        foreach (var r in rewards) PayOut(r.Type, r.Amount);
    }


    public void PayOut(ResourceAmount[] rewards, int times)
    {
        foreach (var r in rewards) PayOut(r.Type, (int)System.Math.Min((long)r.Amount * times, Resource.maxAmount));
    }

    private void NotifyStackers(int baseAmount)
    {
        if (_grid == null) return;
        foreach (var n in new System.Collections.Generic.List<BuildingInstance>(_grid.Neighbours(Cell)))
            if (n.TryGetComponent(out StackerModule s) && s.SourceCell == Cell)
                s.OnSourceProduced(this, baseAmount);
    }

    private void ShowPopup(ResourceType type, int paid)
    {
        if (paid == 0 || type == null) return;
        if (_popupPrefab == null) _popupPrefab = Resources.Load<FloatingText>("FloatingText");
        if (_popupPrefab == null) return;

        Vector3 pos = transform.position + Vector3.up * 1.5f + Vector3.right * Random.Range(-0.3f, 0.3f);
        var popup = Instantiate(_popupPrefab, pos, Quaternion.identity);
        popup.Show($"{(paid > 0 ? "+" : "")}{paid} {type.DisplayName}", type.PopupColor);
    }

    public void CountProduction() => _produceCount++;

    //public void CountProduction()
    //{
    //    _produceCount++;
    //    Debug.Log($"Production Count: {_produceCount}");
    //}


    //public void OnClicked() => PayOut(_data.ClickReward);

    public int AddProduceCount()
    {
        int c = _produceCount;
        return c;
    }

    public bool TryCharge(float mult)
    {
        if (Charged) return false;
        Charged = true;
        _chargeMult = mult;
        return true;
    }

    public void TryDestroy(GameObject moduleToDestroy)  //Destroy stuff goes in here
    {
        if(moduleToDestroy.TryGetComponent(out BuildingInstance b) && !b._exploded)
        {
            b._exploded = true;
            Instantiate(_resources._VFX, b.transform.position, b.transform.rotation);
            Playsfx(_data.Sfx.Explosion);
            ModuleExploded?.Invoke(b);
        }

        if (_wreckagePrefab == null) _wreckagePrefab = Resources.Load<GameObject>("Wreckage");
        if (_wreckagePrefab == null) return;

        Transform moduleTransform = moduleToDestroy.transform;
        Destroy(moduleToDestroy);
        Instantiate(_wreckagePrefab, moduleTransform.position.Flatten(), moduleTransform.rotation);
    }
    
    public void Playsfx(EventReference sfx)
    {
        if (sfx.IsNull)
        {
            Debug.LogError("ERROR: [FMOD] Event not found.");
            return;
        }
        EventInstance instance = RuntimeManager.CreateInstance(sfx);
        instance.set3DAttributes(RuntimeUtils.To3DAttributes(transform.position)); //added to prevent warnings
        RuntimeManager.PlayOneShot(sfx, transform.position);
    }

    private Hovertext FindHoverText()
    {
        GameObject[] textBoxes = GameObject.FindGameObjectsWithTag("ModuleInfoUI");
        foreach (GameObject box in textBoxes)
        {
            if(box.TryGetComponent(out Hovertext hovertext))
            {
                return hovertext;
            }
        }
        return null;

        
    }

    public void DisplayDescription(){
        //GameObject[] textBoxes = GameObject.FindGameObjectsWithTag("ModuleInfoUI");
        //if(textBoxes[0]!=null){
        //    textBoxes[0].GetComponent<Hovertext>().SetDescriptionText(_data.Description);
        //    textBoxes[0].GetComponent<Hovertext>().SetNameText(_data.DisplayName);
        //}
        Hovertext hovertext = FindHoverText();
        if(hovertext != null)
        {
            hovertext.SetDescriptionText(_data.Description);
            hovertext.SetNameText(_data.DisplayName);
        }

    }

    public void HideDescription(){
        //GameObject[] textBoxes = GameObject.FindGameObjectsWithTag("ModuleInfoUI");
        //if(textBoxes[0]!=null){
        //    textBoxes[0].GetComponent<Hovertext>().SetDescriptionText("");
        //    textBoxes[0].GetComponent<Hovertext>().SetNameText("");
        //}

        Hovertext hovertext = FindHoverText();
        if (hovertext != null)
        {
            hovertext.SetDescriptionText("");
            hovertext.SetNameText("");
        }
    }

    public int GetPrice(){
        foreach (var cost in _data.Cost){
                return cost.Amount;
        }
        return 0;
    }

    public void ReportSuccess()
    {
        if (_grid == null) return;
        foreach (var n in new System.Collections.Generic.List<BuildingInstance>(_grid.Neighbours(Cell)))
            if (n.TryGetComponent(out IOutcomeListener l)) l.OnNeighborSuccess();
    }

    public void ReportFailure()
    {
        if (_grid == null) return;
        foreach (var n in new System.Collections.Generic.List<BuildingInstance>(_grid.Neighbours(Cell)))
            if (n.TryGetComponent(out IOutcomeListener l)) l.OnNeighborFailure(this);
    }

}
