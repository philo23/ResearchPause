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

    [HarmonyPatch(typeof(ResearchManager), "FinishProject")]
    internal class Patch_ResearchManager_FinishProject
    {
        private static void Prefix(bool doCompletionDialog)
        {
            if (!(ResearchPauseMod.Settings?.pauseOnResearchFinished ?? false))
            {
                return;
            }

            if (Current.ProgramState == ProgramState.Playing)
            {
                TickManager_Helper.PauseIfUnpaused();
            }
        }
    }

    // These two patches run for every window in the game (including the main
    // menu and the debug log), so they must never throw: check the window type
    // first and treat missing settings as disabled.
    [HarmonyPatch(typeof(Window), nameof(Window.PreOpen))]
    internal class Patch_Window_PreOpen
    {
        private static void Prefix(Window __instance)
        {
            if (!(__instance is MainTabWindow_Research))
            {
                return;
            }

            if (ResearchPauseMod.Settings?.pauseOnResearchWindowOpen ?? false)
            {
                TickManager_Helper.PauseIfUnpaused();
            }
        }
    }

    [HarmonyPatch(typeof(Window), nameof(Window.PreClose))]
    internal class Patch_Window_PreClose
    {
        private static void Prefix(Window __instance)
        {
            if (!(__instance is MainTabWindow_Research))
            {
                return;
            }

            if (ResearchPauseMod.Settings?.pauseOnResearchWindowOpen ?? false)
            {
                TickManager_Helper.UnpausedIfPaused();
            }
        }
    }
}
