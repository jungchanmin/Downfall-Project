namespace Downfall.Core.Check
{
    /// <summary>
    /// 판정 난이도 Tier. MECH_Check_System §17 / §19 (APPROVED v1.0.0).
    /// 값 변경은 Check Core 변경이므로 Director 승인 없이 수정하지 않는다.
    /// </summary>
    public enum DifficultyTier
    {
        VeryEasy,   // 매우 쉬움
        Easy,       // 쉬움
        Normal,     // 보통
        Hard,       // 어려움
        VeryHard,   // 매우 어려움
        Impossible  // 불가능
    }
}
