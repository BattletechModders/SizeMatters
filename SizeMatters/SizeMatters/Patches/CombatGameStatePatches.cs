namespace SizeMatters.Patches
{
    [HarmonyPatch(typeof(CombatGameState), "OnCombatGameDestroyed")]
    static class CombatGameState_OnCombatGameDestroyed
    {
        static void Postfix()
        {
            Mod.Log.Trace?.Log("CGS:OCGD - entered.");

            ModState.Reset();
        }
    }
}
