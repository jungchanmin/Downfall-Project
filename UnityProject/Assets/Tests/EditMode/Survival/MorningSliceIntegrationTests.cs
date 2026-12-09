using System;
using Downfall.Check;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using Result = Downfall.Survival.MorningRoundPrototype<string>.Resolution;

// End-to-end composition of isolated prototypes; it does not wire the actual game scene.
public sealed class MorningSliceIntegrationTests
{
    private const string TestSurvivor = "test-survivor";
    private const string TestEvent = "test-can-event";
    private sealed class FirstTiming : Random { public override int Next(int maxValue) => 0; }
    private sealed class FixedTiming : Random
    {
        private readonly int value;
        public FixedTiming(int value) { this.value = value; }
        public override int Next(int maxValue) { Assert.That(maxValue, Is.EqualTo(2)); return value; }
    }
    private sealed class FixedDice : IDiceProvider
    {
        private readonly int roll;
        public FixedDice(int roll) { this.roll = roll; }
        public int RollD12() => roll;
        public int RollD100() => 50;
    }

    [TestCase(6, true)]
    [TestCase(5, false)]
    public void OrderedSurvivorsObserveCanResultAndCompletedCanIsExcludedNextDay(int roll, bool success)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var history = new EventOutcomeHistoryPrototype();
        MorningRoundPrototype<string> round = null;
        var trace = new System.Collections.Generic.List<string>();
        var transition = new MorningTransitionPrototype(cycle, day =>
        {
            trace.Add($"prepare:{day}");
            round = new MorningRoundPrototype<string>();
            round.TryPlan("A", true, 2, new FixedTiming(0));
            round.TryPlan("B", true, 2, new FixedTiming(0));
        }, day => trace.Add($"settle:{day}"));

        Assert.That(transition.CompletePhase(), Is.True);
        var pass = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A", "B" }, 0);
        string[] Pool(string survivor) => new[] { survivor == "A" ? TestEvent : "test-followup" };
        bool Eligible(string survivor, string id) => survivor == "A"
            ? survival.Survivors[0].ReceivedMealPreviousDay == true && !history.HasCompleted(id)
            : history.TryGetOutcome(TestEvent, out var previousSuccess) && previousSuccess;

        Assert.That(pass.Advance(Pool, Eligible, candidates => 0), Is.True);
        Assert.That(pass.PendingSurvivor, Is.EqualTo("A"));
        var can = new CanInPocketPrototype();
        Assert.That(can.Resolve(new FixedDice(roll)), Is.True);
        Assert.That(history.TryRecord(pass.PendingEvent, can.Result.Success), Is.True);
        pass.FinishEvent();
        Assert.That(pass.Advance(Pool, Eligible, candidates => 0), Is.EqualTo(success));
        if (success)
        {
            Assert.That(pass.PendingSurvivor, Is.EqualTo("B"));
            pass.FinishEvent();
        }
        Assert.That(pass.Advance(Pool, Eligible, candidates => 0), Is.False);
        Assert.That(survival.SharedFood, Is.EqualTo(1));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success));
        while (cycle.CurrentDay == 1) Assert.That(transition.CompletePhase(), Is.True);
        Assert.That(survival.Survivors[0].ReceivedMealPreviousDay, Is.True);
        Assert.That(transition.CompletePhase(), Is.True);
        var nextDay = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A" }, 0);
        Assert.That(nextDay.Advance(Pool, Eligible, candidates => 0), Is.False);
        Assert.That(history.TryGetOutcome(TestEvent, out var recorded), Is.True);
        Assert.That(recorded, Is.EqualTo(success));
        Assert.That(trace, Is.EqualTo(new[] { "settle:1", "prepare:1", "settle:2", "prepare:2" }));
    }

    [TestCase(false, true, Result.NoOccurrence)]
    [TestCase(true, false, Result.NoCandidate)]
    public void NoOccurrenceOrIneligibleBeforePoolDoesNotFallBackAfterMeals(bool occurs, bool previousMeal, Result expected)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: previousMeal);
        MorningMealMilestonesPrototype<string> milestones = null;
        var transition = new MorningTransitionPrototype(cycle, day =>
            milestones = new MorningMealMilestonesPrototype<string>(TestSurvivor, occurs, new FixedTiming(0)));

        Assert.That(transition.CompletePhase(), Is.True);
        Assert.That(milestones.ReachBeforeMeals(new[] { TestEvent },
            id => survival.Survivors[0].ReceivedMealPreviousDay == true,
            candidates => throw new AssertionException("No candidate should be selected."), out _), Is.EqualTo(expected));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success));
        var exit = new MorningExitPrototype<string>(cycle, survival, milestones);
        Assert.That(exit.RequestMorningEnd(new[] { "placeholder-after" }, id => true,
            candidates => throw new AssertionException("Do not retry at another timing.")),
            Is.EqualTo(MorningExitPrototype<string>.Outcome.MorningEnded));
        Assert.That(exit.HasPendingEvent, Is.False);
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Noon));
    }

    [TestCase(0, 6, true)]
    [TestCase(0, 5, false)]
    [TestCase(1, 6, true)]
    public void TwoMilestonesShareOneAttemptAndRespectMealCompletion(int timing, int roll, bool success)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var can = new CanInPocketPrototype();
        var history = new EventOutcomeHistoryPrototype();
        MorningMealMilestonesPrototype<string> milestones = null;
        var transition = new MorningTransitionPrototype(cycle, day =>
            milestones = new MorningMealMilestonesPrototype<string>(TestSurvivor, true, new FixedTiming(timing)));

        Assert.That(transition.CompletePhase(), Is.True);
        var before = milestones.ReachBeforeMeals(new[] { TestEvent },
            id => survival.Survivors[0].ReceivedMealPreviousDay == true && !history.HasCompleted(id),
            candidates => 0, out var selected);
        Assert.That(before, Is.EqualTo(timing == 0 ? Result.Selected : Result.WrongTiming));
        if (timing == 0)
        {
            Assert.That(selected, Is.EqualTo(TestEvent));
            Assert.That(can.Resolve(new FixedDice(roll)), Is.True);
            Assert.That(can.Result.Success, Is.EqualTo(success));
            Assert.That(history.TryRecord(selected, can.Result.Success), Is.True);
            Assert.That(survival.SharedFood, Is.EqualTo(1));
        }

        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success));
        var exit = new MorningExitPrototype<string>(cycle, survival, milestones);
        var outcome = exit.RequestMorningEnd(new[] { "placeholder-after" }, id => true, candidates => 0);
        if (timing == 0)
        {
            Assert.That(outcome, Is.EqualTo(MorningExitPrototype<string>.Outcome.MorningEnded));
            Assert.That(exit.HasPendingEvent, Is.False, "A before-meal event consumes the shared attempt.");
        }
        else
        {
            Assert.That(outcome, Is.EqualTo(MorningExitPrototype<string>.Outcome.EventPending));
            Assert.That(exit.PendingEvent, Is.EqualTo("placeholder-after"));
            Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
            Assert.That(history.HasCompleted(TestEvent), Is.False, "The can is not in the after-meal pool.");
            Assert.That(exit.FinishEvent(), Is.EqualTo(MorningExitPrototype<string>.Outcome.MorningEnded));
        }
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Noon));
        Assert.That(survival.MealsCompletedToday, Is.True);
        Assert.That(survival.SharedFood, Is.Zero);
    }

    [TestCase(6, true)]
    [TestCase(5, false)]
    public void HistoryAndMealsRemainConsistentAcrossTwoTestMornings(int roll, bool expectedSuccess)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var history = new EventOutcomeHistoryPrototype();
        var eventTest = new CanInPocketPrototype();
        MorningRoundPrototype<string> morning = null;
        var preparations = 0;
        var transition = new MorningTransitionPrototype(cycle, day =>
        {
            Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Dawn));
            preparations++;
            morning = new MorningRoundPrototype<string>();
            Assert.That(morning.TryPlan(TestSurvivor, true, 1, new FirstTiming()), Is.True);
        });

        Assert.That(transition.CompletePhase(), Is.True);
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        Assert.That(morning.Resolve(TestSurvivor, 0, new[] { TestEvent },
            id => survival.Survivors[0].ReceivedMealPreviousDay == true && !history.HasCompleted(id),
            c => 0, out var selected), Is.EqualTo(Result.Selected));
        Assert.That(history.HasCompleted(TestEvent), Is.False);
        Assert.That(eventTest.Resolve(new FixedDice(roll)), Is.True);
        Assert.That(eventTest.Result.Success, Is.EqualTo(expectedSuccess));
        Assert.That(history.TryRecord(selected, eventTest.Result.Success), Is.True);
        Assert.That(survival.SharedFood, Is.EqualTo(1), "Anomalous can is not inventory.");
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success), "Event does not block the demo survivor's meal.");
        Assert.That(survival.SharedFood, Is.Zero);

        while (cycle.CurrentDay == 1) Assert.That(transition.CompletePhase(), Is.True);
        Assert.That(survival.Survivors[0].ReceivedMealPreviousDay, Is.True);
        Assert.That(transition.CompletePhase(), Is.True);
        Assert.That(preparations, Is.EqualTo(2));
        Assert.That(morning.Resolve(TestSurvivor, 0, new[] { TestEvent },
            id => survival.Survivors[0].ReceivedMealPreviousDay == true && !history.HasCompleted(id),
            c => throw new AssertionException("Completed event must not be chosen"), out _), Is.EqualTo(Result.NoCandidate));
        Assert.That(history.TryGetOutcome(TestEvent, out var recorded), Is.True);
        Assert.That(recorded, Is.EqualTo(expectedSuccess));
    }
}
