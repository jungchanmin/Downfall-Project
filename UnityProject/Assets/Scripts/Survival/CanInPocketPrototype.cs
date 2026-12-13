using Downfall.Check;

namespace Downfall.Survival
{
    // Test-only numbers and state. The anomalous can is independent of inventory.
    public sealed class CanInPocketPrototype
    {
        public const int TestSanity = 5;
        public const int TestMental = 5;
        public const int TestRequirement = 11;
        public int Sanity { get; private set; } = TestSanity;
        public int Mental { get; private set; } = TestMental;
        public CheckResult Result { get; private set; }

        public bool Resolve(IDiceProvider dice)
        {
            if (Result != null) return false;
            var result = CheckResolver.Resolve(
                new CheckRequest("Sanity (test)", Sanity, TestRequirement), dice);
            Mental -= result.Success ? 2 : 1;
            Sanity -= 1;
            Result = result;
            return true;
        }
    }
}
