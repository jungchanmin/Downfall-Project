using System;

namespace Downfall.Core.Check
{
    /// <summary>System.Random 기반 기본 IDiceProvider. 시드 지정 시 재현 가능.</summary>
    public sealed class SystemRandomDiceProvider : IDiceProvider
    {
        private readonly Random _random;

        public SystemRandomDiceProvider() { _random = new Random(); }
        public SystemRandomDiceProvider(int seed) { _random = new Random(seed); }

        public int RollD12() => _random.Next(1, 13);
        public int RollD100() => _random.Next(1, 101);
    }
}
