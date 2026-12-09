using System;
using Downfall.Survival;
using NUnit.Framework;

public sealed class MorningCandidatePrototypeTests
{
    [Test]
    public void FiltersBeforeChoosingAndReturnsTheSelectedEligibleCandidate()
    {
        var pool = new[] { 10, 11, 12, 13 };
        var calls = 0;
        var found = MorningCandidatePrototype.TryChoose(pool, x => x % 2 == 0, candidates =>
        {
            calls++;
            Assert.That(candidates, Is.EqualTo(new[] { 10, 12 }));
            return 1;
        }, out var selected);
        Assert.That(found, Is.True);
        Assert.That(selected, Is.EqualTo(12));
        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void NoEligibleCandidateMeansNoEventAndDoesNotCallSelection()
    {
        var calls = 0;
        var found = MorningCandidatePrototype.TryChoose(new[] { 1, 3 }, x => x % 2 == 0,
            candidates => { calls++; return 0; }, out var selected);
        Assert.That(found, Is.False);
        Assert.That(selected, Is.EqualTo(0));
        Assert.That(calls, Is.Zero);
    }

    [Test]
    public void ChosenTimingWithEmptyPoolDoesNotRetryAnotherTiming()
    {
        var random = new CountingRandom();
        var timing = MorningTimingPrototype.ChooseTiming(true, 2, random);
        var pools = new[] { new[] { 1 }, Array.Empty<int>() };
        Assert.That(timing, Is.EqualTo(1));
        Assert.That(MorningCandidatePrototype.TryChoose(pools[timing.Value], x => true,
            candidates => throw new AssertionException("Empty pool cannot be selected"), out _), Is.False);
        Assert.That(random.Calls, Is.EqualTo(1));
    }

    [Test]
    public void RejectsOutOfRangeSelectorResult()
    {
        Assert.Throws<InvalidOperationException>(() =>
            MorningCandidatePrototype.TryChoose(new[] { 2 }, x => true, candidates => 1, out _));
    }

    private sealed class CountingRandom : Random
    {
        public int Calls { get; private set; }
        public override int Next(int maxValue) { Calls++; return 1; }
    }
}
