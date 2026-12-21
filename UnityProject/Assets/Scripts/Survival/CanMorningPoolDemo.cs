using System;
using Downfall.Check;
using Downfall.Time;

namespace Downfall.Survival
{
    // Explicitly forced test scenario; not a production event pool or save system.
    public sealed class CanMorningPoolDemo
    {
        public enum Outcome { WrongPhase, NotPrepared, NoOccurrence, NoCandidate, AlreadyResolved, Success, Failure, TimingPassed }
        private readonly DayOneSurvival.Survivor participant;
        private const string EventId = "EVT_A005_CanInPocket";
        private readonly DayOneSurvival survival;
        private readonly EventOutcomeHistoryPrototype history = new EventOutcomeHistoryPrototype();
        private readonly CanInPocketPrototype can = new CanInPocketPrototype();
        private MorningRoundPrototype<string> morning;
        private int preparedDay;
        public bool? CompletedSuccess => can.Result?.Success;

        public CanMorningPoolDemo(DayOneSurvival survival)
            : this(survival, new SurvivorId("demo-survivor-a")) { }

        public CanMorningPoolDemo(DayOneSurvival survival, SurvivorId participantId)
        {
            this.survival = survival ?? throw new ArgumentNullException(nameof(survival));
            if (!survival.TryGetSurvivor(participantId, out participant))
                throw new ArgumentException("Event participant is missing from the roster.", nameof(participantId));
        }

        // Called by the demo view immediately before it asks the existing host to end Dawn.
        // One forced occurrence and one placeholder timing are test data only.
        public void Prepare(int day)
        {
            if (day <= preparedDay) throw new InvalidOperationException("Morning already prepared or day is invalid.");
            var next = new MorningRoundPrototype<string>();
            next.TryPlan(participant.Id.Value, true, 1, new Random());
            morning = next;
            preparedDay = day;
        }

        public Outcome Trigger(int day, DayPhase phase, IDiceProvider dice)
        {
            if (phase != DayPhase.Morning) return Outcome.WrongPhase;
            if (morning == null || preparedDay != day) return Outcome.NotPrepared;
            // This manual pool demo must not present a before-meal event after distribution starts.
            if (survival.MealsCompletedToday) return Outcome.TimingPassed;
            foreach (var survivor in survival.Survivors)
                if (survivor.HasReceivedMealToday) return Outcome.TimingPassed;
            var result = morning.Resolve(participant.Id.Value, 0, new[] { EventId },
                id => participant.ReceivedMealPreviousDay == true && !history.HasCompleted(id),
                candidates => 0, selected =>
                {
                    if (!can.Resolve(dice)) throw new InvalidOperationException("Demo event is already resolved.");
                    if (!history.TryRecord(selected, can.Result.Success)) throw new InvalidOperationException("Demo event history already exists.");
                }, out _);
            switch (result)
            {
                case MorningRoundPrototype<string>.Resolution.NoOccurrence: return Outcome.NoOccurrence;
                case MorningRoundPrototype<string>.Resolution.NoCandidate: return Outcome.NoCandidate;
                case MorningRoundPrototype<string>.Resolution.AlreadyResolved: return Outcome.AlreadyResolved;
                case MorningRoundPrototype<string>.Resolution.WrongTiming: throw new InvalidOperationException("Unexpected demo timing.");
                case MorningRoundPrototype<string>.Resolution.Selected:
                    return can.Result.Success ? Outcome.Success : Outcome.Failure;
                default: throw new InvalidOperationException("Unknown demo result.");
            }
        }
    }
}
