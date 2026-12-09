using System;
using Downfall.Check;
using Downfall.Survival;
using NUnit.Framework;
using Result = Downfall.Survival.MorningRoundPrototype<string>.Resolution;

public sealed class EventOutcomeHistoryPrototypeTests
{
    private const string TestEvent = "test-can-event";
    private sealed class FirstTiming : Random { public override int Next(int maxValue) => 0; }
    private sealed class FixedDice : IDiceProvider
    {
        private readonly int roll;
        public FixedDice(int roll) { this.roll = roll; }
        public int RollD12() => roll;
        public int RollD100() => 50;
    }

    [TestCase(6, true)]
    [TestCase(5, false)]
    public void CompletedOutcomePersistsAcrossMorningsAndPreventsRepeat(int roll, bool success)
    {
        var history = new EventOutcomeHistoryPrototype();
        var can = new CanInPocketPrototype();
        Assert.That(history.TryGetOutcome(TestEvent, out _), Is.False);

        var dayOne = new MorningRoundPrototype<string>();
        Assert.That(dayOne.TryPlan("test-survivor", true, 1, new FirstTiming()), Is.True);
        Assert.That(dayOne.Resolve("test-survivor", 0, new[] { TestEvent }, id => !history.HasCompleted(id), c => 0, out var selected), Is.EqualTo(Result.Selected));
        Assert.That(history.HasCompleted(TestEvent), Is.False, "Selection alone is not completion.");
        Assert.That(can.Resolve(new FixedDice(roll)), Is.True);
        Assert.That(history.TryRecord(selected, can.Result.Success), Is.True);
        Assert.That(history.TryGetOutcome(TestEvent, out var recorded), Is.True);
        Assert.That(recorded, Is.EqualTo(success));
        Assert.That(history.TryRecord(TestEvent, !success), Is.False);
        Assert.That(history.TryGetOutcome(TestEvent, out recorded), Is.True);
        Assert.That(recorded, Is.EqualTo(success));

        var dayTwo = new MorningRoundPrototype<string>();
        Assert.That(dayTwo.TryPlan("test-survivor", true, 1, new FirstTiming()), Is.True);
        Assert.That(dayTwo.Resolve("test-survivor", 0, new[] { TestEvent }, id => !history.HasCompleted(id), c => 0, out _), Is.EqualTo(Result.NoCandidate));
        Assert.That(history.TryGetOutcome(TestEvent, out recorded), Is.True);
        Assert.That(recorded, Is.EqualTo(success));
    }

    [Test]
    public void InvalidIdDoesNotCreateACompletionRecord()
    {
        var history = new EventOutcomeHistoryPrototype();
        Assert.Throws<ArgumentException>(() => history.TryRecord(" ", true));
        Assert.That(history.HasCompleted(TestEvent), Is.False);
    }
}
