using UnityEngine;
using UnityEngine.EventSystems;

public class HoverDescriptionObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string moduleName, moduleDescription;
    //protected GameObject textDescriptionBox;
    protected Hovertext _hoverText;

    void Start()
    {
        FindBox();
    }

    public void OnPointerEnter(PointerEventData eventData){
        if(_hoverText == null) FindBox();
        
        if(_hoverText != null){
            _hoverText.SetDescriptionText(moduleDescription);
            _hoverText.SetNameText(moduleName);
        }
    }

    public void OnPointerExit(PointerEventData eventData){
        if (_hoverText == null) FindBox();        
        if(_hoverText != null){
            _hoverText.SetDescriptionText("");
            _hoverText.SetNameText("");
        }
    }

    public void SetInfo(string s1, string s2){
        moduleName = s1;
        moduleDescription = s2;
    }

    public void FindBox(){
        GameObject[] textBoxes = GameObject.FindGameObjectsWithTag("ModuleInfoUI");
        foreach(GameObject box in textBoxes)
        {
            if(box.TryGetComponent(out Hovertext found))
            {
                _hoverText = found;
                return;
            }
        }

        Debug.LogWarning($"[HoverDescriptionObject] Found {textBoxes.Length} objects with tag 'ModuleInfoUI', but none had a Hovertext component!");
        //if(textBoxes[0] != null){
        //    _hoverText = textBoxes[0];
        //}
    }


}
