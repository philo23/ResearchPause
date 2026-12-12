using Verse;

namespace ResearchPause
{
    public class TickManager_Helper
    {
        // Find.TickManager throws when there's no game loaded (e.g. the research
        // window being torn down while returning to the main menu), so go via
        // Current.Game and do nothing if it isn't there.
        public static void PauseIfUnpaused()
        {
            var tickManager = Current.Game?.tickManager;
            if (tickManager != null && !tickManager.Paused)
            {
                tickManager.TogglePaused();
            }
        }

        public static void UnpausedIfPaused()
        {
            var tickManager = Current.Game?.tickManager;
            if (tickManager != null && tickManager.Paused)
            {
                tickManager.TogglePaused();
            }
        }
    }
}
