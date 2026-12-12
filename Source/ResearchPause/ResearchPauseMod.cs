using UnityEngine;
using Verse;

namespace ResearchPause
{
    public class ResearchPauseMod : Mod
    {
        private readonly ResearchPauseSettings settings;

        /// <summary>
        /// The loaded settings, or null if this mod class was never constructed.
        /// Patches must treat null as "feature disabled" rather than throwing,
        /// since a throwing Window.PreOpen prefix breaks every window in the game.
        /// </summary>
        public static ResearchPauseSettings Settings { get; private set; }

        public ResearchPauseMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<ResearchPauseSettings>();
            Settings = settings;
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var listingStandard = new Listing_Standard();
            listingStandard.Begin(inRect);
            listingStandard.CheckboxLabeled(
                "Automatically pause when a pawn finishes researching",
                ref settings.pauseOnResearchFinished
            );
            listingStandard.CheckboxLabeled(
                "Automatically pause while Research window is open",
                ref settings.pauseOnResearchWindowOpen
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
