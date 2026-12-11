using System;

namespace Downfall.Survival
{
    // Isolated experiment: probability, timing definitions and event pools are not defined here.
    public static class MorningTimingPrototype
    {
        // Test-only occurrence roll. The caller supplies the approved Day Type chance.
        public static bool ChooseOccurrence(int chancePercent, Random random)
        {
            if (chancePercent < 0 || chancePercent > 100) throw new ArgumentOutOfRangeException(nameof(chancePercent));
            if (random == null) throw new ArgumentNullException(nameof(random));
            var roll = random.Next(100);
            if (roll < 0 || roll >= 100) throw new InvalidOperationException("The occurrence selector returned an invalid roll.");
            return roll < chancePercent;
        }

        // UI test modes: forced occurrence, then the three Director-provided example chances.
        public static bool ChooseDemoOccurrence(int mode, Random random)
        {
            if (mode < 0 || mode > 3) throw new ArgumentOutOfRangeException(nameof(mode));
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (mode == 0) return true;
            return ChooseOccurrence(20 + mode * 10, random);
        }

        // The caller supplies the already-determined occurrence and timing count.
        // A null result means no event was scheduled; Random.Next selects each index uniformly.
        public static int? ChooseTiming(bool occurs, int timingCount, Random random)
        {
            if (timingCount <= 0) throw new ArgumentOutOfRangeException(nameof(timingCount));
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (!occurs) return null;
            var index = random.Next(timingCount);
            if (index < 0 || index >= timingCount)
                throw new InvalidOperationException("The timing selector returned an invalid index.");
            return index;
        }
    }
}
