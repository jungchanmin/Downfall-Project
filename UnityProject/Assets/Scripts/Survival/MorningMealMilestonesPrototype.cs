using System;
using System.Collections.Generic;

namespace Downfall.Survival
{
    // Isolated two-timing experiment; the caller owns the morning and actual meal UI.
    public sealed class MorningMealMilestonesPrototype<T>
    {
        private const int BeforeMeals = 0;
        private const int AfterMeals = 1;
        private readonly MorningRoundPrototype<T> round = new MorningRoundPrototype<T>();
        private readonly string survivor;
        private bool beforeVisited;
        private bool completionVisited;
        public bool BeforeMealsVisited => beforeVisited;

        public MorningMealMilestonesPrototype(string survivor, bool occurs, Random timingRandom)
        {
            this.survivor = survivor;
            round.TryPlan(survivor, occurs, 2, timingRandom);
        }

        // The caller invokes this before meal distribution begins.
        public MorningRoundPrototype<T>.Resolution ReachBeforeMeals(IReadOnlyList<T> pool,
            Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select, out T chosen)
        {
            if (beforeVisited || completionVisited) throw new InvalidOperationException("Before-meal milestone already passed.");
            var result = round.Resolve(survivor, BeforeMeals, pool, eligible, select, out chosen);
            beforeVisited = true;
            return result;
        }

        // Both an explicit completion and a Morning-end request use the same milestone.
        public MorningRoundPrototype<T>.Resolution ConfirmMealsCompleted(IReadOnlyList<T> pool,
            Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select, out T chosen)
            => Complete(pool, eligible, select, out chosen);

        public MorningRoundPrototype<T>.Resolution RequestMorningEnd(IReadOnlyList<T> pool,
            Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select, out T chosen)
            => Complete(pool, eligible, select, out chosen);

        private MorningRoundPrototype<T>.Resolution Complete(IReadOnlyList<T> pool,
            Func<T, bool> eligible, Func<IReadOnlyList<T>, int> select, out T chosen)
        {
            if (!beforeVisited) throw new InvalidOperationException("Before-meal milestone has not been reached.");
            if (completionVisited)
            {
                chosen = default;
                return MorningRoundPrototype<T>.Resolution.AlreadyResolved;
            }
            var result = round.Resolve(survivor, AfterMeals, pool, eligible, select, out chosen);
            completionVisited = true;
            return result;
        }
    }
}
