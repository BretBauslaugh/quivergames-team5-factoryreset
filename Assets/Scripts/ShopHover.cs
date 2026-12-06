using UnityEngine;
using UnityEngine.UI;

public class ShopHover : MonoBehaviour
{
    //this script belongs in the ShopHoverCanvas game object.
    [SerializeField] private Image[] hoverImages; //all hover images will be in array so they will be disabled. these must be added manually to save on memory.
    [SerializeField] private GameObject cancelSelectionPrefab; //the image UI to show the cancel selection controls.

    private void Start()
    {
        HideHover(); //so all hover images are not visible at start
    }

    public void ShowHover(Image hoverImage)
    {
        HideHover();
        hoverImage.enabled = true;
        if (cancelSelectionPrefab) cancelSelectionPrefab.SetActive(true);
    }

    public void HideHover()
    {
        foreach (Image hover in hoverImages)
        {
            hover.enabled = false; //disables all images
        }
        if (cancelSelectionPrefab) cancelSelectionPrefab.SetActive(false);
    }
}
