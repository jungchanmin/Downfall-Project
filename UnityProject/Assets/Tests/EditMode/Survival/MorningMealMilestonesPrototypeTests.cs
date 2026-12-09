using System;
using Downfall.Survival;
using NUnit.Framework;
using Result = Downfall.Survival.MorningRoundPrototype<string>.Resolution;

public sealed class MorningMealMilestonesPrototypeTests
{
    private sealed class FixedTiming : Random
    {
        private readonly int timing;
        public int Bound { get; private set; }
        public FixedTiming(int timing) { this.timing = timing; }
        public override int Next(int maxValue) { Bound = maxValue; return timing; }
    }

    [Test]
    public void BeforeTimingUsesBeforePoolAndCannotFireAgainAtCompletion()
    {
        var random = new FixedTiming(0);
        var morning = new MorningMealMilestonesPrototype<string>("A", true, random);
        Assert.That(random.Bound, Is.EqualTo(2));
        Assert.That(morning.ReachBeforeMeals(new[] { "can" }, x => true, c => 0, out var selected), Is.EqualTo(Result.Selected));
        Assert.That(selected, Is.EqualTo("can"));
        Assert.That(morning.ConfirmMealsCompleted(new[] { "after" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
        Assert.That(morning.RequestMorningEnd(new[] { "after" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void AfterTimingIsTriggeredByEitherCompletionPath(bool endRequest)
    {
        var random = new FixedTiming(1);
        var morning = new MorningMealMilestonesPrototype<string>("A", true, random);
        Assert.That(random.Bound, Is.EqualTo(2));
        Assert.That(morning.ReachBeforeMeals(new[] { "can" }, x => true, c => 0, out _), Is.EqualTo(Result.WrongTiming));
        string chosen;
        var result = endRequest
            ? morning.RequestMorningEnd(new[] { "after" }, x => true, c => 0, out chosen)
            : morning.ConfirmMealsCompleted(new[] { "after" }, x => true, c => 0, out chosen);
        Assert.That(result, Is.EqualTo(Result.Selected));
        Assert.That(chosen, Is.EqualTo("after"));
        Assert.That(morning.RequestMorningEnd(new[] { "after" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
    }

    [Test]
    public void EmptyAfterPoolRemainsEmptyWithoutFallingBackToBeforePool()
    {
        var morning = new MorningMealMilestonesPrototype<string>("A", true, new FixedTiming(1));
        Assert.That(morning.ReachBeforeMeals(new[] { "can" }, x => true, c => 0, out _), Is.EqualTo(Result.WrongTiming));
        Assert.That(morning.RequestMorningEnd(Array.Empty<string>(), x => true, c => throw new AssertionException("Empty pool"), out _), Is.EqualTo(Result.NoCandidate));
    }

    [Test]
    public void NoOccurrenceAndNoMealsArePermitted()
    {
        var morning = new MorningMealMilestonesPrototype<string>("A", false, new FixedTiming(0));
        Assert.That(morning.ReachBeforeMeals(new[] { "can" }, x => true, c => 0, out _), Is.EqualTo(Result.NoOccurrence));
        Assert.That(morning.RequestMorningEnd(Array.Empty<string>(), x => true, c => 0, out _), Is.EqualTo(Result.NoOccurrence));
    }
}
