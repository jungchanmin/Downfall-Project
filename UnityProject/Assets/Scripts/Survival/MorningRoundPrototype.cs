using System;
using System.Collections.Generic;

namespace Downfall.Survival
{
    // One instance represents one test morning. It selects candidates, not event effects.
    public sealed class MorningRoundPrototype<T>
    {
        public enum Resolution { NoOccurrence, WrongTiming, NoCandidate, Selected, AlreadyResolved }

        private sealed class Attempt
        {
            public int? Timing;
            public bool Resolved;
            public bool Resolving;
        }

        private readonly Dictionary<string, Attempt> attempts = new Dictionary<string, Attempt>();
        private OrderedPass pendingOrderedPass;
        private bool orderedPassAdvancing;

        // Test-only: decide every occurrence before drawing timings for any survivor.
        public static MorningRoundPrototype<T> PlanRoster(IReadOnlyList<string> survivors,
            Func<string, bool> chooseOccurrence, int timingCount, Random timingRandom)
        {
            if (survivors == null) throw new ArgumentNullException(nameof(survivors));
            if (chooseOccurrence == null) throw new ArgumentNullException(nameof(chooseOccurrence));
            if (timingRandom == null) throw new ArgumentNullException(nameof(timingRandom));
            if (timingCount <= 0) throw new ArgumentOutOfRangeException(nameof(timingCount));
            var roster = new List<string>(survivors);
            var seen = new HashSet<string>();
            foreach (var survivor in roster)
                if (string.IsNullOrWhiteSpace(survivor) || !seen.Add(survivor))
                    throw new ArgumentException("Survivors must be nonempty and unique.", nameof(survivors));

            var occurrences = new bool[roster.Count];
            for (var i = 0; i < roster.Count; i++) occurrences[i] = chooseOccurrence(roster[i]);
            var round = new MorningRoundPrototype<T>();
            for (var i = 0; i < roster.Count; i++) round.TryPlan(roster[i], occurrences[i], timingCount, timingRandom);
            return round;
        }

        // Test-only traversal of one timing. The caller finishes the selected event before advancing.
        public sealed class OrderedPass
        {
            private readonly MorningRoundPrototype<T> round;
            private readonly List<string> survivors;
            private readonly int timing;
            private int index;
            private bool advancing;
            public bool HasPendingEvent { get; private set; }
            public string PendingSurvivor { get; private set; }
            public T PendingEvent { get; private set; }

            public OrderedPass(MorningRoundPrototype<T> round, IReadOnlyList<string> survivors, int timing)
            {
                this.round = round ?? throw new ArgumentNullException(nameof(round));
                if (survivors == null) throw new ArgumentNullException(nameof(survivors));
                this.survivors = new List<string>();
                var seen = new HashSet<string>();
                foreach (var survivor in survivors)
                {
                    if (string.IsNullOrWhiteSpace(survivor) || !seen.Add(survivor))
                        throw new ArgumentException("Survivors must be nonempty and unique.", nameof(survivors));
                    this.survivors.Add(survivor);
                }
                this.timing = timing;
            }

            public bool Advance(Func<string, IReadOnlyList<T>> poolFor,
                Func<string, T, bool> eligible, Func<IReadOnlyList<T>, int> chooseIndex)
            {
                if (poolFor == null) throw new ArgumentNullException(nameof(poolFor));
                if (eligible == null) throw new ArgumentNullException(nameof(eligible));
                if (chooseIndex == null) throw new ArgumentNullException(nameof(chooseIndex));
                if (round.pendingOrderedPass != null || round.orderedPassAdvancing)
                    throw new InvalidOperationException("Finish the pending event before advancing.");
                advancing = true;
                round.orderedPassAdvancing = true;
                try
                {
                    while (index < survivors.Count)
                    {
                        var survivor = survivors[index];
                        var resolution = round.ResolveLazy(survivor, timing, () => poolFor(survivor),
                            item => eligible(survivor, item), chooseIndex, null, out var selected);
                        index++;
                        if (resolution != Resolution.Selected) continue;
                        PendingSurvivor = survivor;
                        PendingEvent = selected;
                        HasPendingEvent = true;
                        round.pendingOrderedPass = this;
                        return true;
                    }
                    return false;
                }
                finally { advancing = false; round.orderedPassAdvancing = false; }
            }

            public void FinishEvent()
            {
                if (!HasPendingEvent || advancing || round.pendingOrderedPass != this)
                    throw new InvalidOperationException("No event can be finished now.");
                HasPendingEvent = false;
                PendingSurvivor = null;
                PendingEvent = default;
                round.pendingOrderedPass = null;
            }
        }

        // Call before Morning in the test harness. Probability and timing definitions are external.
        public bool TryPlan(string survivor, bool occurs, int timingCount, Random random)
        {
            if (string.IsNullOrWhiteSpace(survivor)) throw new ArgumentException("Survivor is required.", nameof(survivor));
            if (attempts.ContainsKey(survivor)) return false;
            var timing = MorningTimingPrototype.ChooseTiming(occurs, timingCount, random);
            attempts.Add(survivor, new Attempt { Timing = timing });
            return true;
        }

        public Resolution Resolve(string survivor, int timing, IReadOnlyList<T> pool,
            Func<T, bool> isEligible, Func<IReadOnlyList<T>, int> chooseIndex, out T selected)
            => Resolve(survivor, timing, pool, isEligible, chooseIndex, null, out selected);

        // Test-only: commit the selection after the supplied operation succeeds.
        public Resolution Resolve(string survivor, int timing, IReadOnlyList<T> pool,
            Func<T, bool> isEligible, Func<IReadOnlyList<T>, int> chooseIndex,
            Action<T> onSelected, out T selected)
        {
            if (pendingOrderedPass != null || orderedPassAdvancing)
                throw new InvalidOperationException("An ordered event is being processed.");
            return ResolveLazy(survivor, timing, () => pool, isEligible, chooseIndex, onSelected, out selected);
        }

        private Resolution ResolveLazy(string survivor, int timing, Func<IReadOnlyList<T>> poolFor,
            Func<T, bool> isEligible, Func<IReadOnlyList<T>, int> chooseIndex,
            Action<T> onSelected, out T selected)
        {
            selected = default;
            if (string.IsNullOrWhiteSpace(survivor)) throw new ArgumentException("Survivor is required.", nameof(survivor));
            if (!attempts.TryGetValue(survivor, out var attempt))
                throw new InvalidOperationException("The survivor has not been planned for this morning.");
            if (attempt.Resolved) return Resolution.AlreadyResolved;
            if (attempt.Resolving) throw new InvalidOperationException("The survivor's attempt is already resolving.");
            if (!attempt.Timing.HasValue) return Resolution.NoOccurrence;
            if (attempt.Timing.Value != timing) return Resolution.WrongTiming;

            attempt.Resolving = true;
            try
            {
                var found = MorningCandidatePrototype.TryChoose(poolFor(), isEligible, chooseIndex, out selected);
                if (found) onSelected?.Invoke(selected);
                attempt.Resolved = true;
                return found ? Resolution.Selected : Resolution.NoCandidate;
            }
            finally { attempt.Resolving = false; }
        }
    }

    // Test-only ordering of the three incident windows and effect-free action milestones.
    public sealed class MorningThreeTimingDemo<T>
    {
        public enum Step { BeforeMealsEvents, Meals, AfterMealsEvents, ActionDecision, AfterActionEvents, ActionSettlement, Complete, DawnBriefing, FreeInteraction }
        private readonly MorningRoundPrototype<T> round;
        private readonly IReadOnlyList<string> survivors;
        private MorningRoundPrototype<T>.OrderedPass pass;
        public Step Current { get; private set; } = Step.BeforeMealsEvents;
        public bool HasPendingEvent => pass != null && pass.HasPendingEvent;
        public string PendingSurvivor => HasPendingEvent ? pass.PendingSurvivor : null;
        public T PendingEvent => HasPendingEvent ? pass.PendingEvent : default;

        public MorningThreeTimingDemo(MorningRoundPrototype<T> round, IReadOnlyList<string> survivors, bool includePrelude = false)
        {
            this.round = round ?? throw new ArgumentNullException(nameof(round));
            if (survivors == null) throw new ArgumentNullException(nameof(survivors));
            this.survivors = new List<string>(survivors);
            pass = new MorningRoundPrototype<T>.OrderedPass(round, this.survivors, 0);
            if (includePrelude) Current = Step.DawnBriefing;
        }

        // Optional test-only milestones, with no world update or interaction effects.
        public void FinishBriefing()
        {
            if (Current != Step.DawnBriefing) throw new InvalidOperationException("Not at the Dawn briefing.");
            Current = Step.FreeInteraction;
        }

        public void StartMeals()
        {
            if (Current != Step.FreeInteraction) throw new InvalidOperationException("Not at the free interaction step.");
            Current = Step.BeforeMealsEvents;
        }

        public bool AdvanceEvents(Func<string, IReadOnlyList<T>> poolFor,
            Func<string, T, bool> eligible, Func<IReadOnlyList<T>, int> chooseIndex)
        {
            if (Current != Step.BeforeMealsEvents && Current != Step.AfterMealsEvents && Current != Step.AfterActionEvents)
                throw new InvalidOperationException("Not at an incident window.");
            if (pass.Advance(poolFor, eligible, chooseIndex)) return true;
            Current = Current == Step.BeforeMealsEvents ? Step.Meals :
                Current == Step.AfterMealsEvents ? Step.ActionDecision : Step.ActionSettlement;
            pass = null;
            return false;
        }

        public void FinishEvent()
        {
            if (pass == null || !pass.HasPendingEvent) throw new InvalidOperationException("No event is pending.");
            pass.FinishEvent();
        }

        public void CompleteMeals()
        {
            if (Current != Step.Meals) throw new InvalidOperationException("Meal distribution is not available.");
            Current = Step.AfterMealsEvents;
            pass = new MorningRoundPrototype<T>.OrderedPass(round, survivors, 1);
        }

        public void ChooseAction()
        {
            if (Current != Step.ActionDecision) throw new InvalidOperationException("Action decision is not available.");
            Current = Step.AfterActionEvents;
            pass = new MorningRoundPrototype<T>.OrderedPass(round, survivors, 2);
        }

        public void SettleAction()
        {
            if (Current != Step.ActionSettlement) throw new InvalidOperationException("Action settlement is not available.");
            Current = Step.Complete;
        }
    }
}
