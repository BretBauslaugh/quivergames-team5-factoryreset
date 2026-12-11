using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PressOnDown : MonoBehaviour, IPointerDownHandler
{
    private Button _button;
        private void Awake() => _button = GetComponent<Button>();

    public void OnPointerDown(PointerEventData e)
    {
        if(e.button != PointerEventData.InputButton.Left) return;
        if(_button == null || !_button.IsInteractable()) return;
        _button.onClick.Invoke();
    }
}
