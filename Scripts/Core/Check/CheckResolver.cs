using System;

namespace Downfall.Core.Check
{
    /// <summary>
    /// 1d12 Check 해석기. MECH_Check_System (APPROVED v1.0.0) 구현.
    ///   Final = 1d12 + Source + Clamp(Sum(Modifiers), -3, +3)
    ///   Final >= Requirement → Success, Margin = Final - Requirement
    /// Natural Critical / 자동 성공·실패 없음 (§22). Opposed Check는 공식 미확정이라 구현하지 않는다 (§21).
    /// Unity 비의존 순수 C#.
    /// </summary>
    public static class CheckResolver
    {
        public const int ModifierMin = -3;
        public const int ModifierMax = 3;
        public const int DieSides = 12;
        public const int FateOverrideFlipMax = 2; // 1d100 = 1~2 → 반전 (§19.1)

        public static CheckResult Resolve(CheckRequest request, IDiceProvider dice)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (dice == null) throw new ArgumentNullException(nameof(dice));

            int rawModifierTotal = 0;
            foreach (CheckModifier m in request.Modifiers) rawModifierTotal += m.Value;
            int modifierTotal = Math.Max(ModifierMin, Math.Min(ModifierMax, rawModifierTotal));

            int flatBonus = request.SourceValue + modifierTotal;

            // 기본 성공 확률이 수학적으로 정확히 100% / 0%인지 판단한다.
            // 주사위 범위는 1~12이므로 최솟값·최댓값만 비교하면 된다.
            bool guaranteedSuccess = 1 + flatBonus >= request.Requirement;
            bool guaranteedFailure = DieSides + flatBonus < request.Requirement;

            // 1d12는 항상 굴려 결과에 기록한다 (추정: 확정 상황의 Check 생략은 Consumer 책임, §19.1).
            int roll = dice.RollD12();
            if (roll < 1 || roll > DieSides)
                throw new InvalidOperationException($"IDiceProvider.RollD12 returned {roll}; expected 1..{DieSides}.");

            int finalValue = roll + flatBonus;
            bool baseSuccess = finalValue >= request.Requirement;

            int? fateRoll = null;
            bool fateApplied = false;
            if (guaranteedSuccess || guaranteedFailure)
            {
                int d100 = dice.RollD100();
                if (d100 < 1 || d100 > 100)
                    throw new InvalidOperationException($"IDiceProvider.RollD100 returned {d100}; expected 1..100.");
                fateRoll = d100;
                fateApplied = d100 <= FateOverrideFlipMax;
            }

            return new CheckResult(roll, request.SourceValue, request.Modifiers, rawModifierTotal,
                                   modifierTotal, finalValue, request.Requirement,
                                   baseSuccess, fateRoll, fateApplied);
        }

        /// <summary>
        /// 기본 Check의 수학적 성공 확률(0~1). Fate Override 미포함. 밸런스 도구/테스트용.
        /// </summary>
        public static double BaseSuccessProbability(int sourceValue, int rawModifierTotal, int requirement)
        {
            int mod = Math.Max(ModifierMin, Math.Min(ModifierMax, rawModifierTotal));
            int minRollNeeded = requirement - sourceValue - mod;
            int successfulFaces = DieSides - Math.Max(1, minRollNeeded) + 1;
            successfulFaces = Math.Max(0, Math.Min(DieSides, successfulFaces));
            return successfulFaces / (double)DieSides;
        }

        /// <summary>Fate Override 포함 최종 성공 확률 (100% → 98%, 0% → 2%).</summary>
        public static double FinalSuccessProbability(int sourceValue, int rawModifierTotal, int requirement)
        {
            double p = BaseSuccessProbability(sourceValue, rawModifierTotal, requirement);
            if (p >= 1.0) return 0.98;
            if (p <= 0.0) return 0.02;
            return p;
        }
    }
}
