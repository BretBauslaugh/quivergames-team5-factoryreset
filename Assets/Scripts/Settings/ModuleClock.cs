using UnityEngine;
using System.Collections;
public static class ModuleClock
{    
    public static bool Frozen { get; private set; }
    public static event System.Action<bool> FrozenChanged;

    public static float DeltaTime => Frozen ? 0f : Time.deltaTime;
    
    public static void SetFrozen(bool frozen)
    {
        if(Frozen == frozen) return;
        Frozen = frozen;
        FrozenChanged?.Invoke(frozen);
    }

    public static IEnumerator Wait(float seconds)
    {
        float t = 0f;
        while(t < seconds)
        {
            t += Time.deltaTime;
            yield return null;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { Frozen = false; FrozenChanged = null; }
}
