using System;
using Downfall.Check;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using Result = Downfall.Survival.MorningRoundPrototype<string>.Resolution;

// A separate scenario for the future pool condition. The existing manual event test remains unconditional.
public sealed class MorningMealHistoryIntegrationTests
{
    private sealed class FirstTiming : Random
    {
        public override int Next(int maxValue) => 0;
    }

    private sealed class FixedDice : IDiceProvider
    {
        public int RollD12() => 6;
        public int RollD100() => 50;
    }

    [TestCase(true)]
    [TestCase(false)]
    public void PreCampaignHistoryFiltersTheDayOneTestCandidate(bool wasFed)
    {
        var cycle = new DayCycle();
        // Survivor A is a test stand-in, not a Rachel identity mapping.
        using var survival = new DayOneSurvival(cycle, 0, 2, 0, firstPreviousDayMeal: wasFed);
        var eventTest = new CanInPocketPrototype();
        var morning = new MorningRoundPrototype<string>();
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Dawn));
        Assert.That(morning.TryPlan("test-survivor", true, 1, new FirstTiming()), Is.True);
        Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(cycle.CurrentPhase, Is.EqualTo(DayPhase.Morning));

        var outcome = morning.Resolve("test-survivor", 0, new[] { "test-can-event" },
            _ => survival.Survivors[0].ReceivedMealPreviousDay == true, eligible => 0, out _);
        Assert.That(outcome, Is.EqualTo(wasFed ? Result.Selected : Result.NoCandidate));
        if (wasFed)
        {
            Assert.That(eventTest.Resolve(new FixedDice()), Is.True);
            Assert.That(eventTest.Result.Success, Is.True);
        }
        else Assert.That(eventTest.Result, Is.Null);
        Assert.That(survival.SharedFood, Is.Zero, "Anomalous can does not alter inventory.");
        Assert.That(survival.Survivors[0].PersonalFood, Is.Zero);

        // No meal was given on Day 1, so Day 2's prior-day record becomes false.
        while (cycle.CurrentDay == 1) Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(survival.Survivors[0].ReceivedMealPreviousDay, Is.False);
        var nextMorning = new MorningRoundPrototype<string>();
        Assert.That(nextMorning.TryPlan("test-survivor", true, 1, new FirstTiming()), Is.True);
        Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(nextMorning.Resolve("test-survivor", 0, new[] { "test-can-event" },
            _ => survival.Survivors[0].ReceivedMealPreviousDay == true, eligible => 0, out _), Is.EqualTo(Result.NoCandidate));
    }
}
