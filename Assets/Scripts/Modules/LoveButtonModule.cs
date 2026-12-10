using UnityEngine;
using TMPro;
using System.Collections;
using FMOD.Studio;
using FMODUnity;
using UnityEngine.UI;

public class LoveButtonModule : MonoBehaviour, IAutoPressable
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
    private BuildingInstance _building;

    void Start()
    {
        if (gameObject.layer == LayerMask.NameToLayer("Preview"))
        {
            enabled = false;
            return;
        }

        _building = GetComponent<BuildingInstance>();
        _event = _building.Data.Event;
        _uiData = _building.Data.UI;
        _sfx = _building.Data.Sfx;

        _ui.SetActive(false);
        _cam = Camera.main;
        _image.color = Color.white;
        StartLoop();
    }

    void OnEnable()
    {
        if (_building != null) StartLoop();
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
            float reduction = _event.Time * CountAdjacent();
            float min = _event.MinTime - reduction;
            float max = _event.MaxTime - reduction;
            yield return new WaitForSeconds(Random.Range(min, max) * _building.PeriodMultiplier());
            yield return RunQTE();
        }
    }

    private int CountAdjacent()
    {
        if(_building.Grid == null) return 0;
        int count = 0;
        foreach(var n in _building.Grid.Neighbours(_building.Cell)) count++;
        return count;
    }

    private IEnumerator RunQTE()
    {
        _image.color = Color.white;

        _ui.SetActive(true);
        Playsfx(_sfx.Appear);
        _qteActive = true;
        //_animator.SetTrigger("ResetValve");

        while (_qteActive)
        {

            _ui.transform.position = _cam.WorldToScreenPoint(transform.position) + (Vector3)_uiData.ScreenOffset;
            _labelText.text = _uiData.Prompt;
            yield return null;

        }
        Playsfx(_sfx.Complete);
        _image.color = Color.green;
        yield return new WaitForSeconds(_uiData.UIShowTime);
        _ui.SetActive(false);
    }

    public void OnPress()
    {
        Playsfx(_sfx.Object);
        _animator.SetTrigger("TurnValve");
        if (_qteActive)
        {
            _building.PayOut(_event.Reward);
            _building.CountProduction();
            _qteActive = false;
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

    private void StartLoop() => StartCoroutine(RandomTrigger());


}
