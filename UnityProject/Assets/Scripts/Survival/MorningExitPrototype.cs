using System;
using System.Collections.Generic;
using Downfall.Time;

namespace Downfall.Survival
{
    // Test-only coordination; actual Host, events, and save system are not connected.
    public sealed class MorningExitPrototype<T>
    {
        public enum Outcome { MealsCompleted, EventPending, MorningEnded }
        private readonly DayCycle cycle;
        private readonly DayOneSurvival survival;
        private readonly MorningMealMilestonesPrototype<T> milestones;
        private readonly Func<bool> advanceMorning;
        private bool completionEvaluated;
        private bool endRequested;
        private bool beforeEventPending;
        public bool HasPendingEvent { get; private set; }
        public T PendingEvent { get; private set; }

        public MorningExitPrototype(DayCycle cycle, DayOneSurvival survival, MorningMealMilestonesPrototype<T> milestones,
            Func<bool> advanceMorning = null)
        {
            this.cycle = cycle ?? throw new ArgumentNullException(nameof(cycle));
            this.survival = survival ?? throw new ArgumentNullException(nameof(survival));
            this.milestones = milestones ?? throw new ArgumentNullException(nameof(milestones));
            this.advanceMorning = advanceMorning ?? cycle.CompletePhase;
        }

        // Test callers must route meal input through this coordinator while using this flow.
        public MorningRoundPrototype<T>.Resolution ReachBeforeMeals(IReadOnlyList<T> pool,
            Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select)
        {
            RequireMorning();
            var result = milestones.ReachBeforeMeals(pool, eligible, select, out var chosen);
            if (result == MorningRoundPrototype<T>.Resolution.Selected)
            {
                beforeEventPending = true;
                HasPendingEvent = true;
                PendingEvent = chosen;
            }
            return result;
        }

        public bool TryServeMeal(int survivorIndex, out DayOneSurvival.Outcome outcome)
        {
            RequireMorning();
            RequireBeforeMealMilestone();
            if (beforeEventPending)
            {
                outcome = default;
                return false;
            }
            outcome = survival.ServeMeal(survivorIndex);
            return true;
        }

        public void FinishBeforeMealEvent()
        {
            RequireMorning();
            if (!beforeEventPending) throw new InvalidOperationException("No before-meal event is pending.");
            beforeEventPending = false;
            HasPendingEvent = false;
            PendingEvent = default;
        }

        public Outcome CompleteMeals(IReadOnlyList<T> afterPool, Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select)
        {
            RequireMorning();
            RequireBeforeMealMilestone();
            if (beforeEventPending) return Outcome.EventPending;
            if (!survival.MealsCompletedToday && survival.CompleteMeals() != DayOneSurvival.Outcome.Success)
                throw new InvalidOperationException("Could not complete meal distribution.");
            if (!completionEvaluated)
            {
                var result = milestones.ConfirmMealsCompleted(afterPool, eligible, select, out var chosen);
                completionEvaluated = true;
                if (result == MorningRoundPrototype<T>.Resolution.Selected)
                {
                    HasPendingEvent = true;
                    PendingEvent = chosen;
                }
            }
            return HasPendingEvent ? Outcome.EventPending : Outcome.MealsCompleted;
        }

        public Outcome RequestMorningEnd(IReadOnlyList<T> afterPool, Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select)
        {
            RequireMorning();
            RequireBeforeMealMilestone();
            if (beforeEventPending) return Outcome.EventPending;
            endRequested = true;
            if (CompleteMeals(afterPool, eligible, select) == Outcome.EventPending) return Outcome.EventPending;
            return Advance();
        }

        public Outcome FinishEvent()
        {
            RequireMorning();
            if (!HasPendingEvent || beforeEventPending) throw new InvalidOperationException("No after-meal event is pending.");
            var outcome = endRequested ? Advance() : Outcome.MealsCompleted;
            HasPendingEvent = false;
            PendingEvent = default;
            return outcome;
        }

        private Outcome Advance()
        {
            if (!advanceMorning() || cycle.CurrentPhase != DayPhase.Noon)
                throw new InvalidOperationException("Morning could not be completed.");
            return Outcome.MorningEnded;
        }

        private void RequireMorning()
        {
            if (cycle.IsCampaignTimeEnded || cycle.CurrentPhase != DayPhase.Morning)
                throw new InvalidOperationException("The prototype requires Morning.");
        }

        private void RequireBeforeMealMilestone()
        {
            if (!milestones.BeforeMealsVisited)
                throw new InvalidOperationException("The before-meal milestone must be reached first.");
        }
    }
}
