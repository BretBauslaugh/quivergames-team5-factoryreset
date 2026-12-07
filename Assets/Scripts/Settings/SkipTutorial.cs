using UI;
using UIComponents;
using UnityEngine;

namespace Settings
{
    [CreateAssetMenu(menuName = "Settings/SkipTutorial")]
    public class SkipTutorial : FloatSetting
    {
        public bool tutorialSkipped; //this is what scripts will actually read.
        public override void SetValue(float newValue)
        {
            base.SetValue(newValue);

            if (newValue < 1f)
            {
                tutorialSkipped = false;
            }
            else tutorialSkipped = true;
        }
    }
}
