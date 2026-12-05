using UnityEngine;

public static class DayNight
{
    public static bool IsNight { get; private set; }
    public static event System.Action<bool> NightChanged;

    public static void SetNight(bool night)
    {
        if(IsNight == night) return;
        IsNight = night;
        NightChanged?.Invoke(night);
    }

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { IsNight = false; NightChanged = null; }
}
