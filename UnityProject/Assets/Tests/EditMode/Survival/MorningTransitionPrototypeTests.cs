using System;
using System.Collections.Generic;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;

public sealed class MorningTransitionPrototypeTests
{
    [Test]
    public void InjectedTransitionRunsAfterSettlementAndPreparation()
    {
        var cycle = new DayCycle();
        var trace = new List<string>();
        var adapter = new MorningTransitionPrototype(cycle,
            day => trace.Add("prepare"), day => trace.Add("settle"),
            () => { trace.Add("host"); return cycle.CompletePhase(); });
        Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(trace, Is.EqualTo(new[] { "settle", "prepare", "host" }));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
    }
    [Test]
    public void ExplicitSettlementPrecedesPreparationAndExistingPhaseTransition()
    {
        var cycle = new DayCycle();
        var trace = new List<string>();
        var settled = false;
        var adapter = new MorningTransitionPrototype(cycle,
            day => { Assert.That(settled, Is.True); trace.Add("prepare:" + cycle.CurrentPhase); },
            day => { settled = true; trace.Add("settle:" + cycle.CurrentPhase); });
        cycle.PhaseEnded += phase => trace.Add("ended:" + phase);
        cycle.PhaseStarted += phase => trace.Add("started:" + phase);
        Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(trace, Is.EqualTo(new[] { "settle:Dawn", "prepare:Dawn", "ended:Dawn", "started:Morning" }));
    }

    [Test]
    public void SettlementFailureDoesNotRunPreparationOrTransitionInTestAdapter()
    {
        var cycle = new DayCycle();
        var prepared = false;
        var adapter = new MorningTransitionPrototype(cycle, day => prepared = true,
            day => throw new InvalidOperationException("test settlement"));
        Assert.Throws<InvalidOperationException>(() => adapter.CompletePhase());
        Assert.That(prepared, Is.False);
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Dawn));
    }
    [Test]
    public void PreparationObservesCurrentDayDawnMealStateBeforeMorning()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var observed = new List<string>();
        var adapter = new MorningTransitionPrototype(cycle, day =>
            observed.Add($"{day}:{cycle.CurrentPhase}:{survival.Survivors[0].ReceivedMealPreviousDay}:{survival.Survivors[0].Hunger}"));

        Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success));
        while (cycle.CurrentDay == 1) Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(adapter.CompletePhase(), Is.True);

        Assert.That(observed, Is.EqualTo(new[] { "1:Dawn:True:2", "2:Dawn:True:3" }));
    }

    [Test]
    public void PreparationOccursBeforeMorningForBothDayOneAndDayTwo()
    {
        var cycle = new DayCycle();
        var trace = new List<string>();
        var adapter = new MorningTransitionPrototype(cycle, day =>
            trace.Add($"prepare:{day}:{cycle.CurrentPhase}"));
        cycle.PhaseStarted += phase => trace.Add($"start:{cycle.CurrentDay}:{phase}");
        Assert.That(trace, Is.Empty, "Initial Dawn has no initialization notification.");
        Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(trace, Is.EqualTo(new[] { "prepare:1:Dawn", "start:1:Morning" }));
        while (cycle.CurrentDay == 1) Assert.That(adapter.CompletePhase(), Is.True);
        trace.Clear();
        Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(trace, Is.EqualTo(new[] { "prepare:2:Dawn", "start:2:Morning" }));
    }

    [Test]
    public void NestedRequestIsRejectedAndPreparationRunsOnce()
    {
        var cycle = new DayCycle();
        MorningTransitionPrototype adapter = null;
        var calls = 0;
        adapter = new MorningTransitionPrototype(cycle, day =>
        {
            calls++;
            Assert.That(adapter.CompletePhase(), Is.False);
        });
        Assert.That(adapter.CompletePhase(), Is.True);
        Assert.That(calls, Is.EqualTo(1));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));
    }

    [Test]
    public void PreparationFailureIsVisibleAndDoesNotAdvanceTheTestAdapter()
    {
        var cycle = new DayCycle();
        var adapter = new MorningTransitionPrototype(cycle, day => throw new InvalidOperationException("test"));
        Assert.Throws<InvalidOperationException>(() => adapter.CompletePhase());
        Assert.That(cycle.CurrentDay, Is.EqualTo(1));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Dawn));
    }
}
