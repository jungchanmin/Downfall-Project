using System;

namespace Downfall.Survival
{
    // Isolated experiment: probability, timing definitions and event pools are not defined here.
    public static class MorningTimingPrototype
    {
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
