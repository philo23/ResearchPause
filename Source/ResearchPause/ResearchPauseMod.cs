using UnityEngine;
using Verse;

namespace ResearchPause
{
    public class ResearchPauseMod : Mod
    {
        /// <summary>
        /// Patches treat missing settings as both features being disabled.
        /// </summary>
        public static ResearchPauseSettings Settings { get; private set; }

        public ResearchPauseMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<ResearchPauseSettings>();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            listingStandard.CheckboxLabeled(
                "Automatically pause when a pawn finishes researching",
                ref Settings.pauseOnResearchFinished
            );
            listingStandard.CheckboxLabeled(
                "Automatically pause while Research window is open",
                ref Settings.pauseOnResearchWindowOpen
            );
            listingStandard.End();
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory()
        {
            return "Research Pause";
        }
    }
}
