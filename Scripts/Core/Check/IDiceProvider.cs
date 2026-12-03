namespace Downfall.Core.Check
{
    /// <summary>
    /// 난수 공급 분리 (MECH_Check_System §36). 테스트에서는 고정 값을 주입한다.
    /// Multiplayer에서는 Host의 Provider만 권위를 가진다 (§37; 네트워킹 구현은 이 범위 밖).
    /// </summary>
    public interface IDiceProvider
    {
        /// <summary>1~12 정수.</summary>
        int RollD12();

        /// <summary>1~100 정수. Fate Override 전용.</summary>
        int RollD100();
    }
}
