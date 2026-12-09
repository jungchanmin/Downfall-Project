using System;
using System.Collections.Generic;
using Downfall.Time;

namespace Downfall.Survival
{
    public sealed class DayOneSurvival : IDisposable
    {
        public enum Outcome
        {
            Success,
            WrongPhase,
            AwayFromHideout,
            AlreadyAtHideout,
            InvalidQuantity,
            InsufficientFood,
            MealLimitReached,
            MealDistributionClosed,
            MealDistributionAlreadyCompleted,
            FullHungerOutsideDemoScope
        }

        public sealed class Survivor
        {
            public string Name { get; }
            public int Hunger { get; internal set; }
            public int PersonalFood { get; internal set; }
            public bool IsAway { get; internal set; }
            // null means the prototype was not given pre-campaign history.
            public bool? ReceivedMealPreviousDay { get; internal set; }
            internal bool HasReceivedMealToday { get; set; }

            internal Survivor(string name, int hunger, bool? previousDayMeal)
            {
                Name = name;
                Hunger = Math.Max(MinimumHunger, Math.Min(MaximumHunger, hunger));
                ReceivedMealPreviousDay = previousDayMeal;
            }
        }

        private const int MinimumHunger = -3;
        private const int MaximumHunger = 10;
        private readonly DayCycle cycle;

        public int SharedFood { get; private set; }
        public bool MealsCompletedToday { get; private set; }
        public IReadOnlyList<Survivor> Survivors { get; }

        public DayOneSurvival(DayCycle cycle, int sharedFood, int firstHunger, int secondHunger,
            bool? firstPreviousDayMeal = null, bool? secondPreviousDayMeal = null)
        {
            this.cycle = cycle ?? throw new ArgumentNullException(nameof(cycle));
            if (sharedFood < 0) throw new ArgumentOutOfRangeException(nameof(sharedFood));

            SharedFood = sharedFood;
            Survivors = Array.AsReadOnly(new[]
            {
                new Survivor("Survivor A", firstHunger, firstPreviousDayMeal),
                new Survivor("Survivor B", secondHunger, secondPreviousDayMeal)
            });
            cycle.DayStarted += OnDayStarted;
        }

        public Outcome ServeMeal(int survivorIndex)
        {
            var survivor = Survivors[survivorIndex];
            if (survivor.IsAway) return Outcome.AwayFromHideout;
            if (!IsPhase(DayPhase.Morning)) return Outcome.WrongPhase;
            if (MealsCompletedToday) return Outcome.MealDistributionClosed;
            if (survivor.HasReceivedMealToday && survivor.Hunger > 0) return Outcome.MealLimitReached;
            if (survivor.Hunger == MaximumHunger) return Outcome.FullHungerOutsideDemoScope;
            if (SharedFood == 0) return Outcome.InsufficientFood;

            SharedFood--;
            survivor.Hunger = Math.Min(MaximumHunger, survivor.Hunger + 2);
            survivor.HasReceivedMealToday = true;
            return Outcome.Success;
        }

        public Outcome CompleteMeals()
        {
            if (!IsPhase(DayPhase.Morning)) return Outcome.WrongPhase;
            if (MealsCompletedToday) return Outcome.MealDistributionAlreadyCompleted;
            MealsCompletedToday = true;
            return Outcome.Success;
        }

        public Outcome SupplyExpedition(int survivorIndex, int amount)
        {
            var survivor = Survivors[survivorIndex];
            if (survivor.IsAway) return Outcome.AwayFromHideout;
            if (!IsPhase(DayPhase.Morning)) return Outcome.WrongPhase;
            if (amount <= 0 || amount > int.MaxValue - survivor.PersonalFood) return Outcome.InvalidQuantity;
            if (amount > SharedFood) return Outcome.InsufficientFood;

            SharedFood -= amount;
            survivor.PersonalFood += amount;
            return Outcome.Success;
        }

        public Outcome Depart(int survivorIndex)
        {
            if (!IsPhase(DayPhase.Noon)) return Outcome.WrongPhase;
            var survivor = Survivors[survivorIndex];
            if (survivor.IsAway) return Outcome.AwayFromHideout;

            survivor.IsAway = true;
            return Outcome.Success;
        }

        public Outcome FindFood(int survivorIndex, int amount)
        {
            if (!IsPhase(DayPhase.Noon)) return Outcome.WrongPhase;
            var survivor = Survivors[survivorIndex];
            if (!survivor.IsAway) return Outcome.AlreadyAtHideout;
            if (amount <= 0 || amount > int.MaxValue - survivor.PersonalFood) return Outcome.InvalidQuantity;

            survivor.PersonalFood += amount;
            return Outcome.Success;
        }

        public Outcome ConfirmReturn(int survivorIndex)
        {
            if (!IsPhase(DayPhase.Evening)) return Outcome.WrongPhase;
            var survivor = Survivors[survivorIndex];
            if (!survivor.IsAway) return Outcome.AlreadyAtHideout;
            if (survivor.PersonalFood > int.MaxValue - SharedFood) return Outcome.InvalidQuantity;

            SharedFood += survivor.PersonalFood;
            survivor.PersonalFood = 0;
            survivor.IsAway = false;
            return Outcome.Success;
        }

        public void Dispose() => cycle.DayStarted -= OnDayStarted;

        private bool IsPhase(DayPhase phase) => !cycle.IsCampaignTimeEnded && cycle.CurrentPhase == phase;

        private void OnDayStarted(int day)
        {
            MealsCompletedToday = false;
            foreach (var survivor in Survivors)
            {
                survivor.Hunger = Math.Max(MinimumHunger, survivor.Hunger - 1);
                survivor.ReceivedMealPreviousDay = survivor.HasReceivedMealToday;
                survivor.HasReceivedMealToday = false;
            }
        }
    }
}
