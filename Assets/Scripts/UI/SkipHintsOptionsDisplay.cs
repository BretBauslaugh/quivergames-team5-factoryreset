using System;
using Settings;
using TMPro;
using UI;
using Unity.VisualScripting;
using UnityEngine;

public class SkipHintsOptionsDisplay : MonoBehaviour
{
    //this lets the options display text update when called for boolean settings.
    [SerializeField] private SkipTutorial skipTutorial;
    [SerializeField] private TextMeshProUGUI optionsText;
    [SerializeField] private Tutorial tutorial; //we want to reference it so we can hide current tutorial hints immediately when skip hints are enabled
    

    private void OnEnable()
    {
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (skipTutorial.tutorialSkipped) optionsText.text = $"Hints: OFF";
        else optionsText.text = $"Hints: ON";
    }

    public void ChangeBool()
    {
        if (skipTutorial.tutorialSkipped) skipTutorial.SetValue(0);
        else skipTutorial.SetValue(1);
        if (tutorial) tutorial.ClearTutorialAll(); //hides current visible tutorial hints in-game. if tutorial is needed because players can hide hints in the main menu before playing and it wouldn't make sense to throw an error since the tutorial object won't exist yet 
    }
    
}
