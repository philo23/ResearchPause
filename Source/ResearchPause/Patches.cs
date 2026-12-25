using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchPause
{
    [StaticConstructorOnStartup]
    public static class Patches
    {
        static Patches()
        {
            var harmony = new Harmony("shrimpee.researchpause");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    [HarmonyPatch(typeof(ResearchManager), nameof(ResearchManager.FinishProject))]
    internal static class Patch_ResearchManager_FinishProject
    {
        private static void Prefix()
        {
            if (Current.ProgramState == ProgramState.Playing &&
                ResearchPauseMod.Settings?.pauseOnResearchFinished == true)
            {
                Current.Game?.tickManager?.Pause();
            }
        }
    }

    [HarmonyPatch(typeof(MainTabWindow_Research), nameof(MainTabWindow_Research.PreOpen))]
    internal static class Patch_Research_PreOpen
    {
        private static void Prefix(MainTabWindow_Research __instance)
        {
            // RimWorld reuses this window, so refresh the flag on every open.
            __instance.forcePause = ResearchPauseMod.Settings?.pauseOnResearchWindowOpen ?? false;
        }
    }
}
