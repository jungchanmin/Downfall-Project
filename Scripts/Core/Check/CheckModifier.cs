namespace Downfall.Core.Check
{
    /// <summary>
    /// 출처가 추적되는 정수 Modifier (MECH_Check_System §14).
    /// 소수 Modifier는 현행 Core Contract에 포함되지 않는다 (§16).
    /// </summary>
    public readonly struct CheckModifier
    {
        /// <summary>UI/디버그/테스트용 출처 라벨. 예: "Equipment: Binoculars".</summary>
        public string Source { get; }
        public int Value { get; }

        public CheckModifier(string source, int value)
        {
            Source = source ?? string.Empty;
            Value = value;
        }
    }
}
