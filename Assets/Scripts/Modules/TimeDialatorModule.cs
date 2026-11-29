using UnityEngine;

public class TimeDialatorModule : MonoBehaviour
{
    private EventSettings _event;
    private UISettings _uiData;
    private SfxSettings _sfx;
    private BuildingInstance _building;

    private float _time;
    private bool _registered;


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
        _time = _event.Time;

        if(QuotaManager.Instance == null) return;

        QuotaManager.Instance.AddTime(_time);
        Debug.Log("yes");
        _registered = true;
    }

    private void OnDestroy()
    {
        if (!_registered) return;
        if(QuotaManager.Instance != null)
        {
            QuotaManager.Instance.RemoveTime(_time);
        }
    }


}
