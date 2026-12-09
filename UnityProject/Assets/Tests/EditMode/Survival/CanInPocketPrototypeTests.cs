using Downfall.Check;
using Downfall.Survival;
using Downfall.Time;
using System;
using NUnit.Framework;

public sealed class CanInPocketPrototypeTests
{
    private sealed class FixedDice : IDiceProvider
    {
        private readonly int roll;
        public FixedDice(int roll) { this.roll = roll; }
        public int RollD12() => roll;
        public int RollD100() => 50;
    }

    [TestCase(6, true, 3)]
    [TestCase(5, false, 4)]
    public void BranchesUseSanityAndApplyMentalOnce(int roll, bool success, int mental)
    {
        var scene = new CanInPocketPrototype();
        Assert.That(scene.Resolve(new FixedDice(roll)), Is.True);
        Assert.That(scene.Result.Success, Is.EqualTo(success));
        Assert.That(scene.Mental, Is.EqualTo(mental));
        Assert.That(scene.Sanity, Is.EqualTo(4));
        Assert.That(scene.Resolve(new FixedDice(roll)), Is.False);
        Assert.That(scene.Mental, Is.EqualTo(mental));
        Assert.That(scene.Sanity, Is.EqualTo(4));
    }

    [TestCase(5)]
    [TestCase(6)]
    public void AnomalousCanDoesNotChangeFoodForEitherOutcome(int roll)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 5, 2, 0);
        Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(survival.SupplyExpedition(1, 2), Is.EqualTo(DayOneSurvival.Outcome.Success));
        var scene = new CanInPocketPrototype();

        Assert.That(scene.Resolve(new FixedDice(roll)), Is.True);
        Assert.That(survival.SharedFood, Is.EqualTo(3));
        Assert.That(survival.Survivors[1].PersonalFood, Is.EqualTo(2));
    }

    [TestCase(5, false)]
    [TestCase(6, true)]
    public void EventResolvesWithAnEmptyHideout(int roll, bool expectedSuccess)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 0, 2, 0);
        var scene = new CanInPocketPrototype();

        Assert.That(scene.Resolve(new FixedDice(roll)), Is.True);
        Assert.That(scene.Result.Success, Is.EqualTo(expectedSuccess));
        Assert.That(survival.SharedFood, Is.Zero);
        Assert.That(survival.Survivors[0].PersonalFood, Is.Zero);
        Assert.That(survival.Survivors[1].PersonalFood, Is.Zero);
    }

    [Test]
    public void FailedEventDoesNotBlockTheDemoMealSystem()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0);
        Assert.That(cycle.CompletePhase(), Is.True);
        var scene = new CanInPocketPrototype();

        Assert.That(scene.Resolve(new FixedDice(5)), Is.True);
        Assert.That(scene.Result.Success, Is.False);
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success));
        Assert.That(survival.SharedFood, Is.Zero);
    }

    [Test]
    public void InvalidRollLeavesEventUnresolvedAndAllowsRetry()
    {
        var scene = new CanInPocketPrototype();
        Assert.Throws<InvalidOperationException>(() => scene.Resolve(new FixedDice(0)));
        Assert.That(scene.Result, Is.Null);
        Assert.That(scene.Sanity, Is.EqualTo(5));
        Assert.That(scene.Mental, Is.EqualTo(5));

        Assert.That(scene.Resolve(new FixedDice(5)), Is.True);
        Assert.That(scene.Result.Success, Is.False);
    }
}
