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

        public void ClearTutorial()
        {
            foreach (GameObject obj in tutorialObjects)
            {
                obj.SetActive(false); //hides every tutorial object
            } 
        }

        public void SetSkipTutorialMode(bool skip) //so buttons can call Tutorial.cs to either skip the tutorial or re-enable it.
        {
            skipTutorial.tutorialSkipped = skip;
        }

        private void Start()
        {
            UpdateTutorial(0);
        }
    }
}
