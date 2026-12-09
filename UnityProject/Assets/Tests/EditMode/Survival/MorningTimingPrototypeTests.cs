using System;
using Downfall.Survival;
using NUnit.Framework;

public sealed class MorningTimingPrototypeTests
{
    private sealed class ControlledRandom : Random
    {
        private readonly int index;
        public int Calls { get; private set; }
        public int Bound { get; private set; }
        public ControlledRandom(int index) { this.index = index; }
        public override int Next(int maxValue)
        {
            Calls++;
            Bound = maxValue;
            return index;
        }
    }

    [Test]
    public void NoOccurrenceDoesNotSelectATiming()
    {
        var random = new ControlledRandom(0);
        Assert.That(MorningTimingPrototype.ChooseTiming(false, 3, random), Is.Null);
        Assert.That(random.Calls, Is.Zero);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void OccurrenceSelectsOneIndexFromAllConfiguredTimings(int selected)
    {
        var random = new ControlledRandom(selected);
        Assert.That(MorningTimingPrototype.ChooseTiming(true, 3, random), Is.EqualTo(selected));
        Assert.That(random.Calls, Is.EqualTo(1));
        Assert.That(random.Bound, Is.EqualTo(3));
    }

    [Test]
    public void InvalidSelectionFailsExplicitly()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MorningTimingPrototype.ChooseTiming(true, 0, new ControlledRandom(0)));
        Assert.Throws<InvalidOperationException>(() => MorningTimingPrototype.ChooseTiming(true, 2, new ControlledRandom(2)));
    }
}
