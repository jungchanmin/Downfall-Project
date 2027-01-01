using System;

namespace Downfall.Survival
{
    // Opaque runtime identity. No save-format or permanent key convention is implied.
    public readonly struct SurvivorId : IEquatable<SurvivorId>
    {
        public string Value { get; }
        public bool IsValid => Value != null;

        public SurvivorId(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim() != value)
                throw new ArgumentException("Expected a nonempty ID without surrounding whitespace.", nameof(value));
            Value = value;
        }

        public bool Equals(SurvivorId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is SurvivorId other && Equals(other);
        public override int GetHashCode() => Value == null ? 0 : StringComparer.Ordinal.GetHashCode(Value);
        public static bool operator ==(SurvivorId a, SurvivorId b) => a.Equals(b);
        public static bool operator !=(SurvivorId a, SurvivorId b) => !a.Equals(b);
        public override string ToString() => Value ?? string.Empty;
    }

    public sealed class SurvivorDefinition
    {
        public SurvivorId Id { get; }
        public string Name { get; }

        public SurvivorDefinition(SurvivorId id, string name)
        {
            if (!id.IsValid) throw new ArgumentException("Missing survivor ID.", nameof(id));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Missing display name.", nameof(name));
            Id = id;
            Name = name;
        }
    }

    // Session inputs only. Current hunger and meal history belong to DayOneSurvival.
    public sealed class SurvivorStart
    {
        public SurvivorDefinition Definition { get; }
        public int Hunger { get; }
        public bool? PreviousDayMeal { get; }

        public SurvivorStart(SurvivorDefinition definition, int hunger, bool? previousDayMeal = null)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Hunger = hunger;
            PreviousDayMeal = previousDayMeal;
        }
    }
}
