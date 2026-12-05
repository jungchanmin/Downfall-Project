using Downfall.Time;

namespace Downfall.FoodTransfer
{
    // Disposable test model; not an implementation of the roster or expedition systems.
    public sealed class FoodTransferPrototype
    {
        public int Storage { get; private set; } = 5;
        public int Personal { get; private set; }
        public bool Away { get; private set; }

        public string Allocate(DayPhase phase, int amount)
        {
            if (phase != DayPhase.Morning || Away) return "Supply requires Morning and a survivor at the hideout.";
            if (amount <= 0 || amount > Storage) return "Invalid amount or insufficient food.";
            if (amount > int.MaxValue - Personal) return "Food quantity is too large.";
            Storage -= amount;
            Personal += amount;
            return "Food supplied.";
        }

        public string Depart(DayPhase phase)
        {
            if (phase != DayPhase.Noon || Away) return "Departure requires Noon and a survivor at the hideout.";
            Away = true;
            return "Survivor departed (test).";
        }

        public string FindFood(DayPhase phase, int amount)
        {
            if (phase != DayPhase.Noon || !Away || amount <= 0) return "Finding food requires an away survivor at Noon.";
            if (amount > int.MaxValue - Personal) return "Food quantity is too large.";
            Personal += amount;
            return "Food found in personal inventory (test).";
        }

        public string ConfirmReturn(DayPhase phase)
        {
            if (phase != DayPhase.Evening || !Away) return "Return confirmation requires an away survivor in Evening.";
            if (Personal > int.MaxValue - Storage) return "Food quantity is too large.";
            Storage += Personal;
            Personal = 0;
            Away = false;
            return "Return confirmed; food transferred.";
        }
    }
}
