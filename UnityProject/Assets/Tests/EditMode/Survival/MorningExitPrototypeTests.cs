using System;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using Exit = Downfall.Survival.MorningExitPrototype<string>.Outcome;
using Round = Downfall.Survival.MorningRoundPrototype<string>.Resolution;

public sealed class MorningExitPrototypeTests
{
    private sealed class AfterTiming : Random { public override int Next(int maxValue) => 1; }
    private sealed class BeforeTiming : Random { public override int Next(int maxValue) => 0; }

    [Test]
    public void SkippingBeforeMealMilestoneCannotChangeMealsOrQueueEnd()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 2, 2, 0);
        cycle.CompletePhase();
        var flow = new MorningExitPrototype<string>(cycle, survival,
            new MorningMealMilestonesPrototype<string>("A", true, new BeforeTiming()));
        Assert.Throws<InvalidOperationException>(() => flow.TryServeMeal(0, out _));
        Assert.Throws<InvalidOperationException>(() => flow.CompleteMeals(Array.Empty<string>(), x => true, c => 0));
        Assert.Throws<InvalidOperationException>(() => flow.RequestMorningEnd(Array.Empty<string>(), x => true, c => 0));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.That(survival.MealsCompletedToday, Is.False);
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        Assert.That(flow.ReachBeforeMeals(new[] { "can" }, x => true, c => 0), Is.EqualTo(Round.Selected));
        flow.FinishBeforeMealEvent();
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        Assert.That(flow.TryServeMeal(0, out var meal), Is.True);
        Assert.That(meal, Is.EqualTo(DayOneSurvival.Outcome.Success));
    }

    [Test]
    public void BeforeMealEventBlocksCoordinatedMealAndEndUntilFinished()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 2, 2, 0);
        cycle.CompletePhase();
        var milestones = new MorningMealMilestonesPrototype<string>("A", true, new BeforeTiming());
        var flow = new MorningExitPrototype<string>(cycle, survival, milestones);
        Assert.That(flow.ReachBeforeMeals(new[] { "can" }, x => true, c => 0), Is.EqualTo(Round.Selected));
        Assert.That(flow.PendingEvent, Is.EqualTo("can"));
        Assert.That(flow.TryServeMeal(0, out _), Is.False);
        Assert.That(flow.CompleteMeals(Array.Empty<string>(), x => true, c => 0), Is.EqualTo(Exit.EventPending));
        Assert.That(flow.RequestMorningEnd(Array.Empty<string>(), x => true, c => 0), Is.EqualTo(Exit.EventPending));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        Assert.That(survival.MealsCompletedToday, Is.False);
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.Throws<InvalidOperationException>(() => flow.FinishEvent());
        flow.FinishBeforeMealEvent();
        Assert.That(flow.TryServeMeal(0, out var meal), Is.True);
        Assert.That(meal, Is.EqualTo(DayOneSurvival.Outcome.Success));
        Assert.That(flow.RequestMorningEnd(new[] { "after" }, x => true, c => 0), Is.EqualTo(Exit.MorningEnded));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Noon));
    }

    private static MorningExitPrototype<string> SetUp(DayCycle cycle, DayOneSurvival survival)
    {
        var timings = new MorningMealMilestonesPrototype<string>("A", true, new AfterTiming());
        Assert.That(timings.ReachBeforeMeals(Array.Empty<string>(), x => true, c => 0, out _), Is.EqualTo(Round.WrongTiming));
        return new MorningExitPrototype<string>(cycle, survival, timings);
    }

    [Test]
    public void InjectedTransitionIsRequestedOnlyAfterPendingEventFinishes()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 2, 0, 0);
        cycle.CompletePhase();
        var timings = new MorningMealMilestonesPrototype<string>("A", true, new AfterTiming());
        timings.ReachBeforeMeals(Array.Empty<string>(), x => true, c => 0, out _);
        var calls = 0;
        var flow = new MorningExitPrototype<string>(cycle, survival, timings, () => { calls++; return cycle.CompletePhase(); });
        Assert.That(flow.RequestMorningEnd(new[] { "test-after-event" }, x => true, c => 0), Is.EqualTo(Exit.EventPending));
        Assert.That(calls, Is.Zero);
        Assert.That(flow.FinishEvent(), Is.EqualTo(Exit.MorningEnded));
        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void EndRequestKeepsMorningUntilAfterMealEventIsFinished()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 2, 0, 0);
        cycle.CompletePhase();
        var flow = SetUp(cycle, survival);
        Assert.That(flow.RequestMorningEnd(new[] { "test-after-event" }, x => true, c => 0), Is.EqualTo(Exit.EventPending));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        Assert.That(survival.MealsCompletedToday, Is.True);
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.MealDistributionClosed));
        Assert.That(survival.SharedFood, Is.EqualTo(2), "Completion without meals consumes no food.");
        Assert.That(flow.PendingEvent, Is.EqualTo("test-after-event"));
        Assert.That(flow.RequestMorningEnd(new[] { "other" }, x => true, c => 0), Is.EqualTo(Exit.EventPending));
        Assert.That(flow.FinishEvent(), Is.EqualTo(Exit.MorningEnded));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Noon));
        Assert.Throws<InvalidOperationException>(() => flow.FinishEvent());
    }

    [Test]
    public void ExplicitCompletionKeepsMorningAfterEventUntilEndIsRequested()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 2, 0, 0);
        cycle.CompletePhase();
        var flow = SetUp(cycle, survival);
        Assert.That(flow.CompleteMeals(new[] { "test-after-event" }, x => true, c => 0), Is.EqualTo(Exit.EventPending));
        Assert.That(flow.FinishEvent(), Is.EqualTo(Exit.MealsCompleted));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
        Assert.That(flow.RequestMorningEnd(new[] { "other" }, x => true, c => 0), Is.EqualTo(Exit.MorningEnded));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Noon));
    }

    [Test]
    public void EmptyPoolOnEndRequestAdvancesWithoutAnEvent()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 0, 0, 0);
        cycle.CompletePhase();
        var flow = SetUp(cycle, survival);
        Assert.That(flow.RequestMorningEnd(Array.Empty<string>(), x => true, c => 0), Is.EqualTo(Exit.MorningEnded));
        Assert.That(survival.MealsCompletedToday, Is.True);
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Noon));
    }
}
