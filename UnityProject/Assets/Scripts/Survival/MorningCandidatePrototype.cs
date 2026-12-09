using System;
using System.Collections.Generic;

namespace Downfall.Survival
{
    // Isolated filtering experiment. The caller supplies the pool for the selected timing.
    // Selection policy is injected because event weighting is not specified yet.
    public static class MorningCandidatePrototype
    {
        // Uniform selection is only a test setting; production weighting is undecided.
        public static int ChooseTestUniformIndex<T>(IReadOnlyList<T> candidates, Random random)
        {
            if (candidates == null) throw new ArgumentNullException(nameof(candidates));
            if (random == null) throw new ArgumentNullException(nameof(random));
            if (candidates.Count == 0) throw new ArgumentException("At least one candidate is required.", nameof(candidates));
            return random.Next(candidates.Count);
        }

        public static bool TryChoose<T>(IReadOnlyList<T> pool, Func<T, bool> isEligible,
            Func<IReadOnlyList<T>, int> chooseIndex, out T selected)
        {
            if (pool == null) throw new ArgumentNullException(nameof(pool));
            if (isEligible == null) throw new ArgumentNullException(nameof(isEligible));
            if (chooseIndex == null) throw new ArgumentNullException(nameof(chooseIndex));

            var candidates = new List<T>();
            foreach (var item in pool)
                if (isEligible(item)) candidates.Add(item);

            if (candidates.Count == 0)
            {
                selected = default;
                return false;
            }

            var readOnly = candidates.AsReadOnly();
            var index = chooseIndex(readOnly);
            if (index < 0 || index >= readOnly.Count)
                throw new InvalidOperationException("The candidate selector returned an invalid index.");
            selected = readOnly[index];
            return true;
        }
    }
}
