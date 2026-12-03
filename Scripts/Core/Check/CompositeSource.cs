using System;

namespace Downfall.Core.Check
{
    /// <summary>
    /// Composite Check Source 계산 (MECH_Check_System §11.1).
    /// Composite Source Value = Floor(Average(required Source Values)). 동일 가중치만 지원한다.
    /// Weighted Composite는 승인되지 않았으므로 구현하지 않는다.
    /// </summary>
    public static class CompositeSource
    {
        public static int Calculate(params int[] sourceValues)
        {
            if (sourceValues == null || sourceValues.Length == 0)
                throw new ArgumentException("At least one source value is required.", nameof(sourceValues));

            long sum = 0;
            foreach (int v in sourceValues) sum += v;

            long count = sourceValues.Length;
            // 음수 합계에서도 올바른 내림이 되도록 floor division을 사용한다.
            long quotient = sum / count;
            if (sum % count != 0 && sum < 0) quotient--;
            return (int)quotient;
        }
    }
}
