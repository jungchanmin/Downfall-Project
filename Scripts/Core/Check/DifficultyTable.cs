using System;

namespace Downfall.Core.Check
{
    /// <summary>
    /// Difficulty Tier → Requirement 매핑. MECH_Check_System §19 (승인된 7/9/11/13/15/17).
    /// 순수 C# 정적 데이터이며 Unity 의존성이 없다.
    /// </summary>
    public static class DifficultyTable
    {
        public static int GetRequirement(DifficultyTier tier)
        {
            switch (tier)
            {
                case DifficultyTier.VeryEasy: return 7;
                case DifficultyTier.Easy: return 9;
                case DifficultyTier.Normal: return 11;
                case DifficultyTier.Hard: return 13;
                case DifficultyTier.VeryHard: return 15;
                case DifficultyTier.Impossible: return 17;
                default: throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown difficulty tier.");
            }
        }

        public static string GetKoreanName(DifficultyTier tier)
        {
            switch (tier)
            {
                case DifficultyTier.VeryEasy: return "매우 쉬움";
                case DifficultyTier.Easy: return "쉬움";
                case DifficultyTier.Normal: return "보통";
                case DifficultyTier.Hard: return "어려움";
                case DifficultyTier.VeryHard: return "매우 어려움";
                case DifficultyTier.Impossible: return "불가능";
                default: throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown difficulty tier.");
            }
        }
    }
}
