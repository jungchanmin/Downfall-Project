using System;
using System.Collections.Generic;

namespace Downfall.Survival
{
    // Test-only in-memory record. Lifetime, persistence and event policies are not specified here.
    public sealed class EventOutcomeHistoryPrototype
    {
        private readonly Dictionary<string, bool> outcomes = new Dictionary<string, bool>();

        public bool HasCompleted(string eventId)
        {
            ValidateId(eventId);
            return outcomes.ContainsKey(eventId);
        }

        public bool TryGetOutcome(string eventId, out bool success)
        {
            ValidateId(eventId);
            return outcomes.TryGetValue(eventId, out success);
        }

        // Caller records only after the event finishes. Never overwrite the first result.
        public bool TryRecord(string eventId, bool success)
        {
            ValidateId(eventId);
            if (outcomes.ContainsKey(eventId)) return false;
            outcomes.Add(eventId, success);
            return true;
        }

        private static void ValidateId(string eventId)
        {
            if (string.IsNullOrWhiteSpace(eventId))
                throw new ArgumentException("Event ID is required.", nameof(eventId));
        }
    }
}
