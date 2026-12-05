using UnityEngine;

public class DayNightControl : MonoBehaviour
{
    public void StartNight() => DayNight.SetNight(true);
    public void StartDay() => DayNight.SetNight(false);
}
