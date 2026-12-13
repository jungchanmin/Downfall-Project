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

    [TestCase(30, 29, true)]
    [TestCase(30, 30, false)]
    [TestCase(40, 39, true)]
    [TestCase(40, 40, false)]
    [TestCase(50, 49, true)]
    [TestCase(50, 50, false)]
    public void OccurrenceUsesSuppliedDayTypeChance(int chance, int roll, bool expected)
    {
        var random = new ControlledRandom(roll);
        Assert.That(MorningTimingPrototype.ChooseOccurrence(chance, random), Is.EqualTo(expected));
        Assert.That(random.Calls, Is.EqualTo(1));
        Assert.That(random.Bound, Is.EqualTo(100));
    }

    [TestCase(1, 29, true)]
    [TestCase(1, 30, false)]
    [TestCase(2, 39, true)]
    [TestCase(2, 40, false)]
    [TestCase(3, 49, true)]
    [TestCase(3, 50, false)]
    public void DemoSelectionUsesChosenChance(int mode, int roll, bool expected)
    {
        var random = new ControlledRandom(roll);
        Assert.That(MorningTimingPrototype.ChooseDemoOccurrence(mode, random), Is.EqualTo(expected));
        Assert.That(random.Calls, Is.EqualTo(1));
    }

    [Test]
    public void ForcedDemoOccurrenceDoesNotConsumeRandomRollAndInvalidModesFail()
    {
        var random = new ControlledRandom(99);
        Assert.That(MorningTimingPrototype.ChooseDemoOccurrence(0, random), Is.True);
        Assert.That(random.Calls, Is.Zero);
        Assert.Throws<ArgumentOutOfRangeException>(() => MorningTimingPrototype.ChooseDemoOccurrence(-1, random));
        Assert.Throws<ArgumentOutOfRangeException>(() => MorningTimingPrototype.ChooseDemoOccurrence(4, random));
        Assert.That(random.Calls, Is.Zero);
    }

    [Test]
    public void InvalidOccurrenceInputsAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => MorningTimingPrototype.ChooseOccurrence(-1, new ControlledRandom(0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => MorningTimingPrototype.ChooseOccurrence(101, new ControlledRandom(0)));
        Assert.Throws<InvalidOperationException>(() => MorningTimingPrototype.ChooseOccurrence(30, new ControlledRandom(100)));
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
