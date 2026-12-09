using System;
using Downfall.Time;

namespace Downfall.Survival
{
    // Test-only adapter: all phase requests must go through this instance for its ordering to apply.
    public sealed class MorningTransitionPrototype
    {
        private readonly DayCycle cycle;
        private readonly Action<int> prepareMorning;
        private readonly Action<int> settleDawn;
        private readonly Func<bool> advancePhase;
        private bool transitioning;

        public MorningTransitionPrototype(DayCycle cycle, Action<int> prepareMorning, Action<int> settleDawn = null,
            Func<bool> advancePhase = null)
        {
            this.cycle = cycle ?? throw new ArgumentNullException(nameof(cycle));
            this.prepareMorning = prepareMorning ?? throw new ArgumentNullException(nameof(prepareMorning));
            this.settleDawn = settleDawn;
            this.advancePhase = advancePhase ?? cycle.CompletePhase;
        }

        public bool CompletePhase()
        {
            if (transitioning || cycle.IsCampaignTimeEnded) return false;
            transitioning = true;
            try
            {
                if (cycle.CurrentPhase == DayPhase.Dawn)
                {
                    var day = cycle.CurrentDay;
                    settleDawn?.Invoke(day);
                    RequireSameDawn(day);
                    prepareMorning(day);
                    RequireSameDawn(day);
                }
                return advancePhase();
            }
            finally { transitioning = false; }
        }

        private void RequireSameDawn(int day)
        {
            if (cycle.CurrentDay != day || cycle.CurrentPhase != DayPhase.Dawn || cycle.IsCampaignTimeEnded)
                throw new InvalidOperationException("Dawn preparation changed the time state.");
        }
    }
}
