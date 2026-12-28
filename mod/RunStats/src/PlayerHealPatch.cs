using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace RunStats;

/// <summary>
/// Player healing is not in the combat history. This read-only prefix reports the HP a player is
/// about to regain, capped at the HP actually missing.
/// </summary>
[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.Heal))]
public static class PlayerHealPatch
{
    public static event Action<Creature, int>? PlayerHealed;

    [HarmonyPrefix]
    public static void Prefix(Creature creature, decimal amount)
    {
        try
        {
            if (!creature.IsPlayer) return;
            int actual = (int)Math.Min(amount, creature.MaxHp - creature.CurrentHp);
            if (actual > 0) PlayerHealed?.Invoke(creature, actual);
        }
        catch (Exception e)
        {
            Godot.GD.PushWarning("[RunStats] player heal hook failed: " + e);
        }
    }
}
