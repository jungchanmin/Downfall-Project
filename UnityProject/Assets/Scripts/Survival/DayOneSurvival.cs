using System;
using System.Collections.Generic;
using Downfall.Time;

namespace Downfall.Survival
{
    public sealed partial class DayOneSurvival : IDisposable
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
            FullHungerOutsideDemoScope,
            UnknownSurvivor,
            NoMealToUndo
        }

        public sealed class Survivor
        {
            public SurvivorDefinition Definition { get; }
            public SurvivorId Id => Definition.Id;
            public string Name => Definition.Name;
            public int Hunger { get; internal set; }
            public int PersonalFood { get; internal set; }
            public int Packed { get; internal set; }
            public bool IsAway { get; internal set; }
            // null means the prototype was not given pre-campaign history.
            public bool? ReceivedMealPreviousDay { get; internal set; }
            internal readonly Stack<int> HungerBeforeMeals = new Stack<int>();
            public int MealsToday => HungerBeforeMeals.Count;
            internal bool HasReceivedMealToday => MealsToday > 0;

            internal Survivor(SurvivorStart start)
            {
                Definition = start.Definition;
                Hunger = Math.Max(MinimumHunger, Math.Min(MaximumHunger, start.Hunger));
                ReceivedMealPreviousDay = start.PreviousDayMeal;
            }
        }

        private const int MinimumHunger = -3;
        private const int MaximumHunger = 10;
        private readonly DayCycle cycle;
        private readonly Dictionary<SurvivorId, int> indices = new Dictionary<SurvivorId, int>();

        public int SharedFood { get; private set; }
        public bool MealsCompletedToday { get; private set; }
        public IReadOnlyList<Survivor> Survivors { get; }

        public DayOneSurvival(DayCycle cycle, int sharedFood, int firstHunger, int secondHunger,
            bool? firstPreviousDayMeal = null, bool? secondPreviousDayMeal = null)
            : this(cycle, sharedFood, new[]
            {
                new SurvivorStart(new SurvivorDefinition(new SurvivorId("demo-survivor-a"), "Survivor A"), firstHunger, firstPreviousDayMeal),
                new SurvivorStart(new SurvivorDefinition(new SurvivorId("demo-survivor-b"), "Survivor B"), secondHunger, secondPreviousDayMeal)
            }) { }

        // The input order determines processing order. UI sorting must use a separate view.
        public DayOneSurvival(DayCycle cycle, int sharedFood, IReadOnlyList<SurvivorStart> roster)
        {
            this.cycle = cycle ?? throw new ArgumentNullException(nameof(cycle));
            if (sharedFood < 0) throw new ArgumentOutOfRangeException(nameof(sharedFood));
            if (roster == null) throw new ArgumentNullException(nameof(roster));
            if (roster.Count == 0) throw new ArgumentException("Empty starting roster.", nameof(roster));

            var members = new Survivor[roster.Count];
            for (var i = 0; i < members.Length; i++)
            {
                var start = roster[i] ?? throw new ArgumentException($"Missing entry at {i}.", nameof(roster));
                var id = start.Definition.Id;
                if (!indices.TryAdd(id, i))
                    throw new ArgumentException($"Duplicate survivor ID '{id}' at {i}.", nameof(roster));
                members[i] = new Survivor(start);
            }

            SharedFood = sharedFood;
            Survivors = Array.AsReadOnly(members);
            cycle.DayStarted += OnDayStarted;
        }

        public bool TryGetSurvivor(SurvivorId id, out Survivor survivor)
        {
            survivor = indices.TryGetValue(id, out var i) ? Survivors[i] : null;
            return survivor != null;
        }

        public Outcome ServeMeal(SurvivorId id) =>
            indices.TryGetValue(id, out var i) ? ServeMeal(i) : Outcome.UnknownSurvivor;

        public Outcome SupplyExpedition(SurvivorId id, int amount) =>
            indices.TryGetValue(id, out var i) ? SupplyExpedition(i, amount) : Outcome.UnknownSurvivor;

        public Outcome Depart(SurvivorId id) =>
            indices.TryGetValue(id, out var i) ? Depart(i) : Outcome.UnknownSurvivor;

        public Outcome FindFood(SurvivorId id, int amount) =>
            indices.TryGetValue(id, out var i) ? FindFood(i, amount) : Outcome.UnknownSurvivor;

        public Outcome ConfirmReturn(SurvivorId id) =>
            indices.TryGetValue(id, out var i) ? ConfirmReturn(i) : Outcome.UnknownSurvivor;

        public Outcome ServeMeal(int survivorIndex)
        {
            var survivor = Survivors[survivorIndex];
            if (survivor.IsAway) return Outcome.AwayFromHideout;
            if (!IsPhase(DayPhase.Morning)) return Outcome.WrongPhase;
            if (MealsCompletedToday) return Outcome.MealDistributionClosed;
            if (survivor.HasReceivedMealToday && survivor.Hunger > 0) return Outcome.MealLimitReached;
            if (survivor.Hunger == MaximumHunger) return Outcome.FullHungerOutsideDemoScope;
            if (SharedFood == 0) return Outcome.InsufficientFood;

            survivor.HungerBeforeMeals.Push(survivor.Hunger);
            SharedFood--;
            survivor.Hunger = Math.Min(MaximumHunger, survivor.Hunger + 2);
            return Outcome.Success;
        }

        public Outcome UndoMeal(SurvivorId id)
        {
            if (!TryGetSurvivor(id, out var survivor)) return Outcome.UnknownSurvivor;
            if (!IsPhase(DayPhase.Morning)) return Outcome.WrongPhase;
            if (MealsCompletedToday) return Outcome.MealDistributionClosed;
            if (survivor.IsAway) return Outcome.AwayFromHideout;
            if (!survivor.HasReceivedMealToday) return Outcome.NoMealToUndo;
            survivor.Hunger = survivor.HungerBeforeMeals.Pop();
            SharedFood++;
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
                survivor.HungerBeforeMeals.Clear();
            }
        }
    }
}
