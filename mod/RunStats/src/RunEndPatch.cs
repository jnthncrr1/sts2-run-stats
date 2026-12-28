using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Save;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace RunStats;

/// <summary>Reports the result of a run once, after the game has finished its own end-of-run work.</summary>
[HarmonyPatch(typeof(RunManager), nameof(RunManager.OnEnded))]
public static class RunEndPatch
{
    public static event Action<SerializableRun, bool, bool>? RunEnded;

    [HarmonyPrefix]
    public static void Before(RunManager __instance, out bool __state) => __state = !__instance.HasRunEnded;

    [HarmonyPostfix]
    public static void After(RunManager __instance, bool isVictory, PostRunProgressUpdateResult __result, bool __state)
    {
        try
        {
            if (__state && __result.run != null) RunEnded?.Invoke(__result.run, isVictory, __instance.IsAbandoned);
        }
        catch (Exception e)
        {
            Godot.GD.PushWarning("[RunStats] run end hook failed: " + e);
        }
    }
}
