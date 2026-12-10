using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using CrowSequence = Il2Cpp.Drama_d1001_OnLoad._DoSequence_Revolt_JoinedCrow_d__182;
using MarkhamSequence = Il2Cpp.Drama_d1001_OnLoad._DoSequence_Revolt_JoinedMarkham_d__184;

namespace EnemyAwareness;

internal sealed class GateBattlePatch
{
    private readonly HarmonyLib.Harmony harmony = new("wat3.steeltown-gates-first-turn");
    private static Drama_d1001_OnLoad? crowEncounter;
    private static float crowOpeningDeadline;

    public void Initialize()
    {
        try
        {
            // IL2CPP inlines iterator creation. The encounter reads each flag inside MoveNext.
            PatchSequence(typeof(CrowSequence), nameof(CrowPrefix));
            PatchSequence(typeof(MarkhamSequence), nameof(MarkhamPrefix));
            var selectTurn = AccessTools.DeclaredMethod(typeof(CombatZone), "SwitchToNextGroup_Server")
                ?? throw new MissingMethodException(nameof(CombatZone), "SwitchToNextGroup_Server");
            harmony.Patch(selectTurn, prefix: new HarmonyMethod(typeof(GateBattlePatch), nameof(FirstTurnPrefix)),
                postfix: new HarmonyMethod(typeof(GateBattlePatch), nameof(FirstTurnPostfix)));
            MelonLogger.Msg("Ready for both Steeltown gate battle branches.");
        }
        catch (Exception ex)
        {
            harmony.UnpatchSelf();
            MelonLogger.Error($"Could not patch the Steeltown gate battle: {ex}");
        }
    }

    public void Unpatch() => harmony.UnpatchSelf();

    public void OnSceneWasUnloaded(string sceneName)
    {
        if (sceneName == "ar_d1001_SteeltownExterior")
            crowEncounter = null;
    }

    private void PatchSequence(Type sequence, string prefix)
    {
        var target = AccessTools.DeclaredMethod(sequence, "MoveNext")
            ?? throw new MissingMethodException(sequence.FullName, "MoveNext");
        harmony.Patch(target, prefix: new HarmonyMethod(typeof(GateBattlePatch), prefix));
    }

    private static void CrowPrefix(CrowSequence __instance)
    {
        var encounter = __instance.__4__this;
        if (encounter == null)
            return;

        if (encounter.sideWCrow_npcsStrikeFirst)
        {
            encounter.sideWCrow_npcsStrikeFirst = false;
            MelonLogger.Msg("Steeltown Gates First Turn: disabled NPC first turn (Crow).");
        }

        // State 3 makes the guards hostile, then yields before the scripted combat start.
        if (__instance.__1__state == 3)
        {
            crowEncounter = encounter;
            crowOpeningDeadline = Time.realtimeSinceStartup + 15f;
            MelonLogger.Msg("Steeltown Gates First Turn: watching for the Crow opening.");
        }
    }

    private static void FirstTurnPrefix(CombatZone __instance, out bool __state)
    {
        __state = false;
        if (crowEncounter == null || Time.realtimeSinceStartup > crowOpeningDeadline ||
            __instance.HasFirstRoundStarted())
            return;

        var instigator = __instance.npcInstigator;
        int rangerCount = __instance.pcs?.Count ?? 0;
        var faction = instigator == null ? (Factions?)null : instigator.faction;
        MelonLogger.Msg($"Steeltown Gates First Turn: Crow opening, instigator={faction?.ToString() ?? "none"}, " +
            $"rangers={rangerCount}, incomingNpcFirst={__instance.npcsGoFirstInCombat}.");
        if (rangerCount == 0 || faction is not (Factions.D_Slavers or Factions.D_Refugees_CrowSupporters))
            return;

        __instance.npcsGoFirstInCombat = false;
        crowEncounter = null;
        __state = true;
    }

    private static void FirstTurnPostfix(CombatZone __instance, bool __state)
    {
        if (__state)
            MelonLogger.Msg($"Steeltown Gates First Turn: Crow opening faction={__instance.startingFaction}.");
    }

    private static void MarkhamPrefix(MarkhamSequence __instance)
    {
        var encounter = __instance.__4__this;
        if (encounter != null && encounter.sideWMarkham_npcsStrikeFirst)
        {
            encounter.sideWMarkham_npcsStrikeFirst = false;
            MelonLogger.Msg("Steeltown Gates First Turn: disabled NPC first turn (Markham).");
        }
    }
}
