using System;
using System.Collections.Generic;

namespace Downfall.Core.Check
{
    /// <summary>
    /// 판정 요청 (MECH_Check_System §6). Actor / Context 필드는 Technical Specification에서
    /// 확정되지 않았으므로 포함하지 않는다 (UNDEFINED, 소비 시스템이 필요할 때 추가).
    /// Source는 이미 계산된 정수 값을 받는다 (§11: Check System은 계산된 값만 받는다).
    /// </summary>
    public sealed class CheckRequest
    {
        private static readonly CheckModifier[] NoModifiers = new CheckModifier[0];

        /// <summary>디버그/UI 라벨. 예: "Exploration".</summary>
        public string SourceLabel { get; }
        public int SourceValue { get; }
        public int Requirement { get; }
        public IReadOnlyList<CheckModifier> Modifiers { get; }

        public CheckRequest(string sourceLabel, int sourceValue, int requirement,
                            IReadOnlyList<CheckModifier> modifiers = null)
        {
            SourceLabel = sourceLabel ?? string.Empty;
            SourceValue = sourceValue;
            Requirement = requirement;
            Modifiers = modifiers ?? NoModifiers;
        }

        public CheckRequest(string sourceLabel, int sourceValue, DifficultyTier difficulty,
                            IReadOnlyList<CheckModifier> modifiers = null)
            : this(sourceLabel, sourceValue, DifficultyTable.GetRequirement(difficulty), modifiers)
        {
        }
    }
}
