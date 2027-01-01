using Downfall.Check;
using System;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using Outcome = Downfall.Survival.CanMorningPoolDemo.Outcome;

public sealed class CanMorningPoolDemoTests
{
    private sealed class FixedDice : IDiceProvider
    {
        private readonly int roll;
        public FixedDice(int roll) { this.roll = roll; }
        public int RollD12() => roll;
        public int RollD100() => 50;
    }

    [TestCase(true, Outcome.Success)]
    [TestCase(false, Outcome.NoCandidate)]
    public void EligibilityFollowsParticipantInsteadOfFirstSeat(bool received, Outcome expected)
    {
        var cycle = new DayCycle();
        var target = new SurvivorId("test-r");
        using var game = new DayOneSurvival(cycle, 0, new[]
        {
            new SurvivorStart(new SurvivorDefinition(new SurvivorId("test-g"), "가빈"), 1, !received),
            new SurvivorStart(new SurvivorDefinition(target, "레이첼"), 1, received),
            new SurvivorStart(new SurvivorDefinition(new SurvivorId("test-o"), "오스틴"), 1)
        });
        Assert.Throws<ArgumentException>(() => new CanMorningPoolDemo(game, new SurvivorId("absent")));
        var demo = new CanMorningPoolDemo(game, target);
        demo.Prepare(1);
        cycle.CompletePhase();
        Assert.That(demo.Trigger(1, cycle.CurrentPhase, new FixedDice(6)), Is.EqualTo(expected));
        Assert.That(game.SharedFood, Is.Zero);
    }

    [TestCase(6, Outcome.Success)]
    [TestCase(5, Outcome.Failure)]
    public void PreparedDayOneTriggersOnceAndCompletedEventIsNotACandidateOnDayTwo(int roll, Outcome expected)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var demo = new CanMorningPoolDemo(survival);
        Assert.That(demo.CompletedSuccess, Is.Null);
        Assert.That(demo.Trigger(1, DayPhase.Morning, new FixedDice(roll)), Is.EqualTo(Outcome.NotPrepared));
        demo.Prepare(1);
        Assert.That(demo.Trigger(1, DayPhase.Dawn, new FixedDice(roll)), Is.EqualTo(Outcome.WrongPhase));
        Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(demo.Trigger(cycle.CurrentDay, cycle.CurrentPhase, new FixedDice(roll)), Is.EqualTo(expected));
        Assert.That(demo.CompletedSuccess, Is.EqualTo(expected == Outcome.Success));
        Assert.That(demo.Trigger(cycle.CurrentDay, cycle.CurrentPhase, new FixedDice(roll)), Is.EqualTo(Outcome.AlreadyResolved));
        Assert.That(survival.SharedFood, Is.EqualTo(1));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(DayOneSurvival.Outcome.Success));
        while (cycle.CurrentDay == 1) Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(survival.Survivors[0].ReceivedMealPreviousDay, Is.True);
        demo.Prepare(2);
        Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(demo.Trigger(cycle.CurrentDay, cycle.CurrentPhase, new FixedDice(roll)), Is.EqualTo(Outcome.NoCandidate));
    }

    [Test]
    public void InvalidRollCanBeRetriedWithoutConsumingTheMorningAttempt()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var demo = new CanMorningPoolDemo(survival);
        demo.Prepare(1);
        Assert.That(cycle.CompletePhase(), Is.True);

        Assert.Throws<InvalidOperationException>(() => demo.Trigger(1, cycle.CurrentPhase, new FixedDice(0)));
        Assert.That(demo.CompletedSuccess, Is.Null);
        Assert.That(survival.SharedFood, Is.EqualTo(1));
        Assert.That(demo.Trigger(1, cycle.CurrentPhase, new FixedDice(5)), Is.EqualTo(Outcome.Failure));
        Assert.That(demo.CompletedSuccess, Is.False);
        Assert.That(demo.Trigger(1, cycle.CurrentPhase, new FixedDice(6)), Is.EqualTo(Outcome.AlreadyResolved));
    }

    [Test]
    public void MissingPreviousMealDoesNotBecomeAnEvent()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 0, 2, 0, firstPreviousDayMeal: false);
        var demo = new CanMorningPoolDemo(survival);
        demo.Prepare(1);
        Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(demo.Trigger(1, cycle.CurrentPhase, new FixedDice(6)), Is.EqualTo(Outcome.NoCandidate));
        Assert.That(survival.SharedFood, Is.Zero);
    }

    [TestCase(false)]
    [TestCase(true)]
    public void BeforeMealEventCannotBeTriggeredAfterDistributionBegins(bool completeWithoutServing)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var demo = new CanMorningPoolDemo(survival);
        demo.Prepare(1);
        Assert.That(cycle.CompletePhase(), Is.True);
        if (completeWithoutServing)
            Assert.That(survival.CompleteMeals(), Is.EqualTo(DayOneSurvival.Outcome.Success));
        else
            Assert.That(survival.ServeMeal(1), Is.EqualTo(DayOneSurvival.Outcome.Success));
        Assert.That(demo.Trigger(1, cycle.CurrentPhase, new FixedDice(6)), Is.EqualTo(Outcome.TimingPassed));
        Assert.That(demo.CompletedSuccess, Is.Null);
    }
}
