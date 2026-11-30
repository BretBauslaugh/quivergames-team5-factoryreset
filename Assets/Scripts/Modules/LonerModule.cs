using UnityEngine;
using UnityEngine.Rendering;

public class LonerModule : TimeModule
{
    private EventSettings _event;
    private UISettings _uiData;
    private SfxSettings _sfx;
    protected override void Start()
    {
        base.Start();
        if (!enabled) return;
        _event = Building.Data.Event;
        _uiData = Building.Data.UI;
        _sfx = Building.Data.Sfx;
    }


    

    protected override void OnTick()
    {
        int count = CountAdjacent();
        Debug.Log(count);
        if(count >= 4)
        {
            OnFailed();
            return;
        }

        float reduction = 1f - (_event.Multiplier * count);
        
        foreach(var r in Data.Production)
        {
            int amount = Mathf.RoundToInt(r.Amount * reduction);
            if(amount > 0) Building.PayOut(r.Type, amount);
        }
        
        Building.CountProduction();
    }

    private int CountAdjacent()
    {
        if (Building.Grid == null) return 0;
        int count = 0;
        foreach (var n in Building.Grid.Neighbours(Building.Cell)) count++;
        return count;
    }

    public void OnFailed()
    {
        if (_event.DestroyOnFail) Building.TryDestroy(this.gameObject);
    }
}
