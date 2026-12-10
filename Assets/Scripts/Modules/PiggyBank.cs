using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using FMOD.Studio;
using FMODUnity;

public class PiggyBank : TimeModule
{

    [Header("UI")]
    [SerializeField] GameObject _ui;
    [SerializeField] private TMP_Text _labelText;
    [SerializeField] private Image _image;
    [SerializeField] private Animator _animator;

    public bool EventActive => _qteActive;

    private EventSettings _event;
    private UISettings _uiData;
    private SfxSettings _sfx;

    private bool _qteActive = false;
    private Camera _cam;
    private bool _success;    
    private int _counter;

    protected override void Start()
    {
        base.Start();
        if (!enabled) return;
        _event = Building.Data.Event;
        _uiData = Building.Data.UI;
        _sfx = Building.Data.Sfx;
        
        _counter = _event.MinValue;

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
        _qteActive = true;
        _ui.SetActive(true);

        //float time = _event.Time;
        while (_qteActive)
        {
            //time -= Time.deltaTime;

            _ui.transform.position = _cam.WorldToScreenPoint(transform.position) + (Vector3)_uiData.ScreenOffset;

            _labelText.text = _uiData.Prompt;
            yield return null;

        }
        _qteActive = false;        
        yield return new WaitForSeconds(_uiData.UIShowTime);
        _ui.SetActive(false);
    }

    public void OnPress()
    {
        Playsfx(_sfx.Press);
        _animator.SetTrigger("PlayAnim");
        if (Time.timeScale == 0f) return;
        if (_qteActive)
        {
            _counter++;
            Building.PayOut(_event.Reward);
            Playsfx(_sfx.Object);

        }
        Debug.Log(_counter);
        _qteActive = false;
    }

    protected override void OnTick()
    {
        foreach (var r in Data.Production)
        {
            Building.PayOut(r.Type, r.Amount * _counter);
        }
        Building.CountProduction(); 
        Debug.Log(_counter);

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
    
    private void OnFailed()
    {


    }

    private void StartLoop() => StartCoroutine(RandomTrigger());
}
