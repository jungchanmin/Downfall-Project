using System;
using System.Collections.Generic;
using Downfall.Time;

namespace Downfall.Survival
{
    public sealed partial class DayOneSurvival
    {
        internal bool Pack(Survivor person)
        {
            if (!MealsCompletedToday || SupplyExpedition(person.Id, 1) != Outcome.Success) return false;
            person.Packed++;
            return true;
        }

        internal bool Unpack(Survivor person, int count)
        {
            if (!IsPhase(DayPhase.Morning) || !MealsCompletedToday || person.IsAway ||
                count <= 0 || count > person.Packed || count > person.PersonalFood ||
                count > int.MaxValue - SharedFood) return false;
            person.Packed -= count;
            person.PersonalFood -= count;
            SharedFood += count;
            return true;
        }

        // Validate the whole transfer before the clock changes. The session owns the cycle.
        internal bool Launch(IReadOnlyList<Survivor> party, Func<bool> advance)
        {
            if (!IsPhase(DayPhase.Morning) || !MealsCompletedToday) return false;
            var selected = new HashSet<Survivor>();
            foreach (var p in party)
                if (p == null || !TryGetSurvivor(p.Id, out var member) || member != p || !selected.Add(p))
                    return false;

            long balance = SharedFood;
            long total = balance;
            foreach (var p in Survivors)
            {
                if (p.IsAway || p.Packed < 0 || p.Packed > p.PersonalFood) return false;
                if (!selected.Contains(p)) balance += p.Packed;
                total += selected.Contains(p) ? p.PersonalFood : p.Packed;
            }
            // Reserve room for the single scripted find as well as every return.
            if (total + (party.Count > 0 ? 1 : 0) > int.MaxValue || !advance()) return false;
            SharedFood = (int)balance;
            foreach (var p in Survivors)
            {
                p.IsAway = selected.Contains(p);
                if (p.IsAway) continue;
                p.PersonalFood -= p.Packed;
                p.Packed = 0;
            }
            return true;
        }

        internal bool ReturnParty(List<Survivor> party, Survivor finder, Func<bool> advance,
            out ExpeditionReceipt receipt)
        {
            receipt = null;
            if (!IsPhase(DayPhase.Noon)) return false;
            var members = new HashSet<Survivor>(party);
            if (members.Count != party.Count || !members.Contains(finder)) return false;
            long total = SharedFood;
            foreach (var p in Survivors)
            {
                if (p.IsAway != members.Remove(p)) return false;
                if (!p.IsAway) continue;
                total += p.PersonalFood;
            }
            if (members.Count != 0 || total > int.MaxValue) return false;
            var report = new ExpeditionReceipt(SharedFood, party, finder);
            if (!advance()) return false;
            receipt = report;
            SharedFood = (int)total;
            foreach (var p in party)
            {
                p.PersonalFood = 0;
                p.Packed = 0;
                p.IsAway = false;
            }
            return true;
        }
    }

    public sealed class ExpeditionReceipt
    {
        public readonly struct Entry
        {
            public SurvivorId Id { get; }
            public string Name { get; }
            public int Packed { get; }
            public int Found { get; }
            public int Returned { get; }

            internal Entry(DayOneSurvival.Survivor p, bool finder)
            {
                Id = p.Id;
                Name = p.Name;
                Packed = p.Packed;
                Found = finder ? 1 : 0;
                Returned = p.PersonalFood;
            }
        }

        public int Before { get; }
        public int After { get; }
        public IReadOnlyList<Entry> Entries { get; }

        internal ExpeditionReceipt(int before, List<DayOneSurvival.Survivor> party,
            DayOneSurvival.Survivor finder)
        {
            Before = before;
            var entries = party.ConvertAll(p => new Entry(p, p == finder));
            Entries = entries.AsReadOnly();
            long sum = before;
            foreach (var row in entries) sum += row.Returned;
            After = checked((int)sum);
        }
    }
}
