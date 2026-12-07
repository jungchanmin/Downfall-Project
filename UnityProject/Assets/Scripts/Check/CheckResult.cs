using System.Collections.Generic;

namespace Downfall.Check
{
    /// <summary>판정 결과 (MECH_Check_System §7, §15). 불변.</summary>
    public sealed class CheckResult
    {
        /// <summary>1d12 결과. 확정 성공/실패라 굴림을 생략했으면 null.</summary>
        public int? Roll { get; }
        public int SourceValue { get; }
        public IReadOnlyList<CheckModifier> Modifiers { get; }
        /// <summary>Clamp 이전 Modifier 원본 합계.</summary>
        public int RawModifierTotal { get; }
        /// <summary>Clamp(sum, -3, +3) 적용 후 실제 사용된 합계.</summary>
        public int ModifierTotal { get; }
        /// <summary>Roll이 생략되면 null.</summary>
        public int? FinalValue { get; }
        public int Requirement { get; }
        /// <summary>FinalValue - Requirement. Roll이 생략된 확정 상황(Fate Override 경로)에서는 null.</summary>
        public int? Margin { get; }
        /// <summary>Fate Override 반영 후 최종 성공 여부.</summary>
        public bool Success { get; }
        /// <summary>Fate Override 이전의 기본 결과(확정 성공 true / 확정 실패 false 포함).</summary>
        public bool BaseSuccess { get; }
        /// <summary>Fate Override Roll(1d100)을 굴렸다면 그 값, 아니면 null.</summary>
        public int? FateOverrideRoll { get; }
        /// <summary>Fate Override로 결과가 반전되었는지.</summary>
        public bool FateOverrideApplied { get; }

        public CheckResult(int? roll, int sourceValue, IReadOnlyList<CheckModifier> modifiers,
                           int rawModifierTotal, int modifierTotal, int? finalValue, int requirement,
                           bool baseSuccess, int? fateOverrideRoll, bool fateOverrideApplied)
        {
            Roll = roll;
            SourceValue = sourceValue;
            Modifiers = modifiers;
            RawModifierTotal = rawModifierTotal;
            ModifierTotal = modifierTotal;
            FinalValue = finalValue;
            Requirement = requirement;
            Margin = finalValue.HasValue ? finalValue.Value - requirement : (int?)null;
            BaseSuccess = baseSuccess;
            FateOverrideRoll = fateOverrideRoll;
            FateOverrideApplied = fateOverrideApplied;
            Success = fateOverrideApplied ? !baseSuccess : baseSuccess;
        }
    }
}
