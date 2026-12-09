using System;
using Settings;
using UIComponents;
using UnityEngine;

namespace UI //Rider standard
{
    public class Tutorial : MonoBehaviour
    {
        public int tutorialIndex; //key to let other scripts know which part in the tutorial the player is in
        [SerializeField] private GameObject[] tutorialObjects; //list of tutorial objects
        [SerializeField] private GameObject[] nonLinearTutorialObjects; //list of non-linear tutorial objects (objects that can run while mandatory tutorials are present)
        //public bool skipTutorial; //tutorial won't show up if its enabled. public so scriptable objects can modify this.
        [SerializeField] private bool autoStart; //starts first tutorialObject at Start()
        [SerializeField] private SkipTutorial skipTutorial;

        

        public void UpdateTutorial(int tutorialNum)
        {
            ClearTutorial();
            if (skipTutorial.tutorialSkipped) return;
            tutorialObjects[tutorialNum].SetActive(true); //shows selected object
            tutorialIndex = tutorialNum;
        }
        public void ShowNonLinearTutorial(int tutorialNum)
        {
            if (skipTutorial.tutorialSkipped) return;
            nonLinearTutorialObjects[tutorialNum].SetActive(true); //shows selected object
        }

        public void ClearTutorial() //only linear tutorials
        {
            foreach (GameObject obj in tutorialObjects)
            {
                obj.SetActive(false); //hides every tutorial object
            } 
        }
        
        public void ClearTutorialAll() //hard clear for all tutorials.
        {
            foreach (GameObject obj in tutorialObjects)
            {
                obj.SetActive(false); //hides every tutorial object
            } 
            foreach (GameObject obj in nonLinearTutorialObjects)
            {
                obj.SetActive(false); //hides every non-linear tutorial object
            } 
        }

        public void SetSkipTutorialMode(bool skip) //so buttons can call Tutorial.cs to either skip the tutorial or re-enable it.
        {
            skipTutorial.tutorialSkipped = skip;
        }

        private void Start()
        {
            ClearTutorialAll();
            UpdateTutorial(0);
        }
    }
}
