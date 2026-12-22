using System;
using System.Collections.Generic;
using Downfall.Time;
using Downfall.Check;
using Step = Downfall.Survival.MorningThreeTimingDemo<string>.Step;

namespace Downfall.Survival
{
    public enum HideoutCommand
    {
        ReadReport, OpenMap, CloseMap, LivingRoom, Kitchen, BeginMeals, Serve, CloseMeals,
        Rest, Guard, Talk, FinishEvent, Settle, Advance, Speak, LeaveConversation,
        UndoMeal, MealReaction, ResolveCan
    }

    // The cycle never escapes this session. UI callbacks carry their originating revision.
    public sealed class HideoutSession : IDisposable
    {
        readonly DayCycle cycle = new DayCycle();
        readonly DayOneSurvival survival;
        readonly MorningTransitionPrototype transition;
        readonly Random random;
        readonly Func<string, IReadOnlyList<string>> candidates;
        readonly Func<string, string, bool> eligible;
        readonly string[] ids;
        MorningThreeTimingDemo<string> morning;
        bool busy, disposed;
        static readonly SurvivorId Rachel = new SurvivorId("SURV_RACHEL_LOPEZ");
        const string CanId = "EVT_A005_CanInPocket";
        readonly CanInPocketPrototype can = new CanInPocketPrototype();
        readonly IDiceProvider dice;
        int canDay;
        public bool? CanSuccessToday => canDay == Day ? can.Result.Success : (bool?)null;
        public bool CanPending => Pending && Incident == CanId && Participant == Rachel.Value && dice != null;
        public DayOneSurvival.Outcome? MealResult { get; private set; }

        public string Reaction(SurvivorId id)
        {
            if (!survival.MealsCompletedToday || Stage != Step.ActionDecision || Pending ||
                !survival.TryGetSurvivor(id, out var person) || person.IsAway) return null;
            if (id == Rachel && CanSuccessToday.HasValue)
                return (CanSuccessToday.Value ? "CanSuccess" : "CanFailure") +
                    (person.MealsToday > 0 ? "Received" : "Skipped");
            return person.MealsToday > 0 ? "Received" : null;
        }

        IReadOnlyList<string> Candidates(string id)
        {
            if (dice != null && id == Rachel.Value && morning.Current == Step.BeforeMealsEvents &&
                can.Result == null && survival.TryGetSurvivor(Rachel, out var person) &&
                !person.IsAway && person.ReceivedMealPreviousDay == true)
                return new[] {CanId};
            return Array.Empty<string>();
        }

        public static HideoutSession Playable() => Playable(null, null);

        public static HideoutSession Playable(Random random, IDiceProvider dice) =>
            new HideoutSession(random, null, null, dice ?? new SystemRandomDiceProvider());

        public int Revision { get; private set; }
        public DayOneSurvival.Survivor Speaker { get; private set; }
        public bool MapOpen { get; private set; }
        public bool InKitchen { get; private set; }
        public HideoutCommand? Action { get; private set; }
        public int Day => cycle.CurrentDay;
        public DayPhase Phase => cycle.CurrentPhase;
        public bool Ended => cycle.IsCampaignTimeEnded;
        public Step? Stage => Phase == DayPhase.Morning ? morning.Current : null;
        public bool Pending => morning != null && morning.HasPendingEvent;
        public string Incident => morning?.PendingEvent;
        public string Participant => morning?.PendingSurvivor;
        public int Food => survival.SharedFood;
        public IReadOnlyList<DayOneSurvival.Survivor> Roster => survival.Survivors;

        public HideoutSession(Random random = null, Func<string, IReadOnlyList<string>> candidates = null,
            Func<string, string, bool> eligible = null) : this(random, candidates, eligible, null) { }

        private HideoutSession(Random random, Func<string, IReadOnlyList<string>> candidates,
            Func<string, string, bool> eligible, IDiceProvider dice)
        {
            this.dice = dice;
            this.random = random ?? new Random();
            this.candidates = candidates ?? Candidates;
            this.eligible = eligible ?? ((_, _) => true);
            // Fixture values only. Replace with approved starting stats when available.
            survival = new DayOneSurvival(cycle, 5, new[]
            {
                new SurvivorStart(new SurvivorDefinition(Rachel, "레이첼 로페즈"), 0, dice != null ? true : (bool?)null),
                Start("SURV_GAVIN_JACKSON", "가빈 잭슨"),
                Start("SURV_AUSTIN_WOOD", "오스틴 우드")
            });
            ids = new string[Roster.Count];
            for (int i = 0; i < ids.Length; i++) ids[i] = Roster[i].Id.Value;
            transition = new MorningTransitionPrototype(cycle, Prepare);
        }

        static SurvivorStart Start(string key, string name) =>
            new SurvivorStart(new SurvivorDefinition(new SurvivorId(key), name), 0);

        void Prepare(int day)
        {
            MealResult = null;
            // Quiet day fixture. Occurrences are drawn once before timings.
            var plan = MorningRoundPrototype<string>.PlanRoster(ids,
                _ => MorningTimingPrototype.ChooseOccurrence(30, random), 3, random);
            morning = new MorningThreeTimingDemo<string>(plan, ids, true);
            morning.FinishBriefing();
        }

        bool Scan()
        {
            morning.AdvanceEvents(candidates, eligible, pool => random.Next(pool.Count));
            return true;
        }

        public bool Try(HideoutCommand command, int revision, SurvivorId recipient = default)
        {
            if (disposed || busy || revision != Revision || Ended) return false;
            busy = true;
            try
            {
                if (!Apply(command, recipient)) return false;
                Revision++;
                return true;
            }
            finally { busy = false; }
        }

        bool Apply(HideoutCommand command, SurvivorId recipient)
        {
            if (Phase == DayPhase.Dawn)
                return command == HideoutCommand.ReadReport && transition.CompletePhase();
            if (Phase != DayPhase.Morning)
            {
                if (command != HideoutCommand.Advance || !transition.CompletePhase()) return false;
                if (Phase == DayPhase.Dawn) { Action = null; InKitchen = false; }
                return true;
            }
            if (Pending)
            {
                if (CanPending && !CanSuccessToday.HasValue)
                {
                    if (command != HideoutCommand.ResolveCan || !can.Resolve(dice)) return false;
                    canDay = Day;
                    return true;
                }
                if (command != HideoutCommand.FinishEvent) return false;
                morning.FinishEvent();
                return Scan();
            }
            if (Speaker != null)
            {
                if (command != HideoutCommand.LeaveConversation) return false;
                Speaker = null;
                return true;
            }
            if (MapOpen)
            {
                if (command == HideoutCommand.Kitchen) InKitchen = true;
                else if (command == HideoutCommand.LivingRoom) InKitchen = false;
                else if (command != HideoutCommand.CloseMap) return false;
                MapOpen = false;
                return true;
            }
            switch (Stage)
            {
                case Step.FreeInteraction:
                    if (command == HideoutCommand.Speak)
                    {
                        if (!survival.TryGetSurvivor(recipient, out var person) || person.IsAway) return false;
                        Speaker = person;
                        return true;
                    }
                    if (command == HideoutCommand.OpenMap) { MapOpen = true; return true; }
                    if (!InKitchen || command != HideoutCommand.BeginMeals) return false;
                    morning.StartMeals();
                    return Scan();
                case Step.Meals:
                    if (command == HideoutCommand.Serve || command == HideoutCommand.UndoMeal)
                    {
                        MealResult = command == HideoutCommand.Serve
                            ? survival.ServeMeal(recipient) : survival.UndoMeal(recipient);
                        return MealResult == DayOneSurvival.Outcome.Success;
                    }
                    if (command != HideoutCommand.CloseMeals ||
                        survival.CompleteMeals() != DayOneSurvival.Outcome.Success) return false;
                    morning.CompleteMeals();
                    return Scan();
                case Step.ActionDecision:
                    if (command == HideoutCommand.MealReaction && Reaction(recipient) != null &&
                        survival.TryGetSurvivor(recipient, out var recipientState))
                    {
                        Speaker = recipientState;
                        return true;
                    }
                    if (command != HideoutCommand.Rest && command != HideoutCommand.Guard &&
                        command != HideoutCommand.Talk) return false;
                    Action = command;
                    morning.ChooseAction();
                    return Scan();
                case Step.ActionSettlement:
                    if (command != HideoutCommand.Settle) return false;
                    morning.SettleAction();
                    return transition.CompletePhase();
                default: return false;
            }
        }

        public void Dispose()
        {
            disposed = true;
            survival.Dispose();
        }
    }
}
