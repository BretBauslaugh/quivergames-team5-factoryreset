using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using FMOD.Studio;
using FMODUnity;

public class AirPumpModule : TimeModule, IAutoPressable
{
    [Header("UI")]
    [SerializeField] GameObject _ui;
    [SerializeField] private TMP_Text _labelText;
    [SerializeField] private TMP_Text _timeText;
    [SerializeField] private Image _image;    
    [Header("References")]
    [SerializeField] private Animator _animator;

    public bool EventActive => _qteActive;

    private EventSettings _event;
    private UISettings _uiData;
    private SfxSettings _sfx;

    private bool _qteActive = false;
    private Camera _cam;
    private bool _success;
    [SerializeField]private int _pressed = 0;
    [SerializeField]private int _counter;

    protected override void Start()
    {
        base.Start();
        if (!enabled) return;
        _event = Building.Data.Event;
        _uiData = Building.Data.UI;
        _sfx = Building.Data.Sfx;

        _counter = _event.PressNeeded*2;

        _ui.SetActive(false);
        _cam = Camera.main;
        _image.color = Color.white;
        StartLoop();
    }

    void OnEnable()
    {
        if (Building != null) StartLoop();
    }

    void OnDisable()
    {
        StopAllCoroutines();
        _qteActive = false;
        if (_ui != null) _ui.SetActive(false);
    }

    private IEnumerator RandomTrigger()
    {

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(_event.MinTime, _event.MaxTime) * Building.PeriodMultiplier());
            yield return RunQTE();
        }
    }

    private IEnumerator RunQTE()
    {
        _image.color = Color.white;
        _pressed = 0;
        _qteActive = true;
        _ui.SetActive(true);

        float time = _event.Time;
        while (time > 0f && _pressed < _event.PressNeeded)
        {
            time -= Time.deltaTime;

            _ui.transform.position = _cam.WorldToScreenPoint(transform.position) + (Vector3)_uiData.ScreenOffset;

            _labelText.text = $"{_uiData.Prompt} {_pressed}/{_event.PressNeeded}";
            _timeText.text = $"({Mathf.CeilToInt(time)}s)";
            yield return null;

        }
        _counter += Mathf.Min (_pressed*2, _event.PressNeeded*2);
        _qteActive = false;
        _labelText.text = $"PRESS {_pressed}/{_event.PressNeeded}";
        yield return new WaitForSeconds(_uiData.UIShowTime);
        _ui.SetActive(false);
    }

    public void OnPress()
    {
        Playsfx(_sfx.Press);
        if (Time.timeScale == 0f) return;
        if (_qteActive)
        {
            _pressed++;
            _animator.SetTrigger("PlayAnim");
            Playsfx(_sfx.Object);
        }
        
    }
    
    public void Playsfx(EventReference sfx)
    {
        if (sfx.IsNull)
        {
            Debug.LogError("ERROR: [FMOD] Event not found.");
            return;
        }
        EventInstance instance = RuntimeManager.CreateInstance(sfx);
        instance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform.position)); //added to prevent warnings
        RuntimeManager.PlayOneShot(sfx, transform.position);
    }

    protected override void OnTick()
    {
        foreach (var r in Data.Production)
        {
            if(_counter>0){
                Building.PayOut(r.Type, r.Amount);
            }
        }
        Building.CountProduction();
        if(_counter > 0) _counter--;
        
    }

    private void OnFailed()
    {
        

    }

    private void StartLoop() => StartCoroutine(RandomTrigger());
}
