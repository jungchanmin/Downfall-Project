using System;
using Downfall.Survival;
using NUnit.Framework;
using Result = Downfall.Survival.MorningRoundPrototype<string>.Resolution;

public sealed class MorningRoundPrototypeTests
{
    private sealed class FixedRandom : Random
    {
        private readonly int index;
        public int Calls { get; private set; }
        public FixedRandom(int index) { this.index = index; }
        public override int Next(int maxValue) { Calls++; return index; }
    }

    [Test]
    public void OptionalPreludeWaitsForBriefingAndMealSelectionBeforeEvaluatingEvents()
    {
        var round = new MorningRoundPrototype<string>();
        var survivors = new[] { "A" };
        Assert.That(round.TryPlan("A", true, 3, new FixedRandom(0)), Is.True);
        var demo = new MorningThreeTimingDemo<string>(round, survivors, includePrelude: true);
        var poolCalls = 0;
        string[] Pool(string survivor) { poolCalls++; return new[] { survivor + " event" }; }
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.DawnBriefing));
        Assert.Throws<InvalidOperationException>(() => demo.StartMeals());
        Assert.Throws<InvalidOperationException>(() => demo.AdvanceEvents(Pool, (s, e) => true, c => 0));
        Assert.That(poolCalls, Is.Zero);
        demo.FinishBriefing();
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.FreeInteraction));
        Assert.Throws<InvalidOperationException>(() => demo.FinishBriefing());
        Assert.Throws<InvalidOperationException>(() => demo.CompleteMeals());
        Assert.Throws<InvalidOperationException>(() => demo.AdvanceEvents(Pool, (s, e) => true, c => 0));
        Assert.That(poolCalls, Is.Zero);
        demo.StartMeals();
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.BeforeMealsEvents));
        Assert.That(demo.AdvanceEvents(Pool, (s, e) => true, c => 0), Is.True);
        Assert.That(demo.PendingSurvivor, Is.EqualTo("A"));
        Assert.That(poolCalls, Is.EqualTo(1));
        demo.FinishEvent();
        Assert.That(demo.AdvanceEvents(Pool, (s, e) => true, c => 0), Is.False);
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.Meals));
    }

    [Test]
    public void PreludeThroughSettlementPreservesIncidentOrderAndEarlierOutcome()
    {
        var round = new MorningRoundPrototype<string>();
        var survivors = new[] { "A", "B" };
        round.TryPlan("A", true, 3, new FixedRandom(0));
        round.TryPlan("B", true, 3, new FixedRandom(2));
        var demo = new MorningThreeTimingDemo<string>(round, survivors, includePrelude: true);
        var earlierCompleted = false;
        var visited = new System.Collections.Generic.List<string>();
        string[] Pool(string survivor) => new[] { survivor + " event" };
        bool Eligible(string survivor, string candidate) => survivor == "A" || earlierCompleted;
        bool Advance() => demo.AdvanceEvents(Pool, Eligible, candidates => 0);

        demo.FinishBriefing();
        demo.StartMeals();
        Assert.That(Advance(), Is.True);
        visited.Add(demo.PendingSurvivor);
        earlierCompleted = true; // Stand-in for completion; no gameplay effect is specified.
        demo.FinishEvent();
        Assert.That(Advance(), Is.False);
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.Meals));
        demo.CompleteMeals();
        Assert.That(Advance(), Is.False);
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.ActionDecision));
        demo.ChooseAction();
        Assert.That(Advance(), Is.True);
        visited.Add(demo.PendingSurvivor);
        demo.FinishEvent();
        Assert.That(Advance(), Is.False);
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.ActionSettlement));
        demo.SettleAction();
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.Complete));
        Assert.That(visited, Is.EqualTo(new[] { "A", "B" }));
    }

    [Test]
    public void ThreeTimingDemoRequiresMealsActionAndSettlementInOrder()
    {
        var round = new MorningRoundPrototype<string>();
        var survivors = new[] { "A", "B", "C" };
        for (var i = 0; i < survivors.Length; i++) round.TryPlan(survivors[i], true, 3, new FixedRandom(i));
        var demo = new MorningThreeTimingDemo<string>(round, survivors);
        Assert.Throws<InvalidOperationException>(() => demo.ChooseAction());
        for (var timing = 0; timing < 3; timing++)
        {
            Assert.That(demo.AdvanceEvents(s => new[] { s }, (s, e) => true, c => 0), Is.True);
            Assert.That(demo.PendingSurvivor, Is.EqualTo(survivors[timing]));
            Assert.Throws<InvalidOperationException>(() => demo.AdvanceEvents(s => new[] { s }, (s, e) => true, c => 0));
            demo.FinishEvent();
            Assert.That(demo.AdvanceEvents(s => new[] { s }, (s, e) => true, c => 0), Is.False);
            if (timing == 0)
            {
                Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.Meals));
                demo.CompleteMeals();
            }
            else if (timing == 1)
            {
                Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.ActionDecision));
                demo.ChooseAction();
            }
        }
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.ActionSettlement));
        demo.SettleAction();
        Assert.That(demo.Current, Is.EqualTo(MorningThreeTimingDemo<string>.Step.Complete));
    }

    [Test]
    public void RosterPlanningDecidesAllOccurrencesBeforeAnyTimingDraw()
    {
        var random = new FixedRandom(2);
        var order = new System.Collections.Generic.List<string>();
        var survivors = new[] { "A", "B", "C" };
        var round = MorningRoundPrototype<string>.PlanRoster(survivors, survivor =>
        {
            Assert.That(random.Calls, Is.Zero);
            order.Add(survivor);
            return survivor != "B";
        }, 3, random);
        Assert.That(order, Is.EqualTo(survivors));
        Assert.That(random.Calls, Is.EqualTo(2));
        Assert.That(round.Resolve("A", 2, new[] { "a" }, x => true, c => 0, out _), Is.EqualTo(Result.Selected));
        Assert.That(round.Resolve("B", 2, new[] { "b" }, x => true, c => 0, out _), Is.EqualTo(Result.NoOccurrence));
        Assert.That(round.Resolve("C", 2, new[] { "c" }, x => true, c => 0, out _), Is.EqualTo(Result.Selected));
    }

    [Test]
    public void RosterPlanningRejectsDuplicateSurvivorsBeforeAnyRoll()
    {
        var random = new FixedRandom(0);
        var occurrenceCalls = 0;
        Assert.Throws<ArgumentException>(() => MorningRoundPrototype<string>.PlanRoster(new[] { "A", "A" },
            _ => { occurrenceCalls++; return true; }, 3, random));
        Assert.That(occurrenceCalls, Is.Zero);
        Assert.That(random.Calls, Is.Zero);
    }

    [TestCase(0)]
    [TestCase(1)]
    [TestCase(2)]
    public void FiveSurvivorsAtTheSameTimingAreAllHandledInRosterOrder(int timing)
    {
        var round = new MorningRoundPrototype<string>();
        var survivors = new[] { "A", "B", "C", "D", "E" };
        foreach (var survivor in survivors)
            Assert.That(round.TryPlan(survivor, true, 3, new FixedRandom(timing)), Is.True);

        var pass = new MorningRoundPrototype<string>.OrderedPass(round, survivors, timing);
        foreach (var survivor in survivors)
        {
            Assert.That(pass.Advance(s => new[] { s + " event" }, (s, e) => true, c => 0), Is.True);
            Assert.That(pass.PendingSurvivor, Is.EqualTo(survivor));
            pass.FinishEvent();
        }
        Assert.That(pass.Advance(s => new[] { s + " event" }, (s, e) => true, c => 0), Is.False);
    }

    [Test]
    public void FiveFailedOccurrenceRollsDoNotLoadAnyTimingPool()
    {
        var round = new MorningRoundPrototype<string>();
        var survivors = new[] { "A", "B", "C", "D", "E" };
        foreach (var survivor in survivors)
        {
            var occurs = MorningTimingPrototype.ChooseOccurrence(30, new FixedRandom(30));
            Assert.That(occurs, Is.False);
            Assert.That(round.TryPlan(survivor, occurs, 3, new FixedRandom(0)), Is.True);
        }

        for (var timing = 0; timing < 3; timing++)
        {
            var pass = new MorningRoundPrototype<string>.OrderedPass(round, survivors, timing);
            Assert.That(pass.Advance(_ => throw new AssertionException("A failed occurrence must not load a pool."),
                (s, e) => true, c => 0), Is.False);
        }
    }

    [Test]
    public void ThreeTimingPassesSkipEmptyPoolWithoutRerollingOrBlockingOthers()
    {
        var round = new MorningRoundPrototype<string>();
        var survivors = new[] { "A", "B", "C", "D" };
        var emptyTiming = new FixedRandom(1);
        round.TryPlan("A", true, 3, new FixedRandom(0));
        round.TryPlan("B", true, 3, emptyTiming);
        round.TryPlan("C", true, 3, new FixedRandom(1));
        round.TryPlan("D", true, 3, new FixedRandom(2));
        var visited = new System.Collections.Generic.List<string>();
        for (var timing = 0; timing < 3; timing++)
        {
            var pass = new MorningRoundPrototype<string>.OrderedPass(round, survivors, timing);
            while (pass.Advance(s => s == "B" ? Array.Empty<string>() : new[] { s }, (s, e) => true, c => 0))
            {
                visited.Add(pass.PendingSurvivor);
                pass.FinishEvent();
            }
        }
        Assert.That(visited, Is.EqualTo(new[] { "A", "C", "D" }));
        Assert.That(emptyTiming.Calls, Is.EqualTo(1));
        Assert.That(round.Resolve("B", 1, new[] { "late" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void OrderedPassWaitsForEarlierEventBeforeEvaluatingNextSurvivor(bool allowSecond)
    {
        var round = new MorningRoundPrototype<string>();
        var random = new FixedRandom(0);
        round.TryPlan("A", true, 2, random);
        round.TryPlan("B", true, 2, random);
        var order = new[] { "A", "B" };
        var pass = new MorningRoundPrototype<string>.OrderedPass(round, order, 0);
        order[0] = "changed after construction";
        var state = !allowSecond;
        var secondEvaluations = 0;
        bool Eligible(string survivor, string candidate)
        {
            if (survivor == "A") return true;
            secondEvaluations++;
            return state;
        }
        Assert.That(pass.Advance(s => new[] { s + " event" }, Eligible, c => 0), Is.True);
        Assert.That(pass.PendingSurvivor, Is.EqualTo("A"));
        Assert.That(secondEvaluations, Is.Zero);
        Assert.Throws<InvalidOperationException>(() => pass.Advance(s => new[] { s }, Eligible, c => 0));
        state = allowSecond;
        pass.FinishEvent();
        Assert.That(pass.Advance(s => new[] { s + " event" }, Eligible, c => 0), Is.EqualTo(allowSecond));
        Assert.That(secondEvaluations, Is.EqualTo(1));
        if (allowSecond)
        {
            Assert.That(pass.PendingSurvivor, Is.EqualTo("B"));
            pass.FinishEvent();
        }
        Assert.That(pass.Advance(s => new[] { s }, Eligible, c => 0), Is.False);
    }

    [Test]
    public void OrderedPassRejectsDuplicateSurvivors()
    {
        var round = new MorningRoundPrototype<string>();
        Assert.Throws<ArgumentException>(() => new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A", "A" }, 0));
    }

    [Test]
    public void SeparatePassCannotAdvanceUntilPendingEventFinishes()
    {
        var round = new MorningRoundPrototype<string>();
        round.TryPlan("A", true, 2, new FixedRandom(0));
        round.TryPlan("B", true, 2, new FixedRandom(1));
        var before = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A", "B" }, 0);
        var after = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A", "B" }, 1);
        Assert.That(before.Advance(s => new[] { s }, (s, e) => true, c => 0), Is.True);
        Assert.Throws<InvalidOperationException>(() => after.Advance(s => new[] { s }, (s, e) => true, c => 0));
        Assert.Throws<InvalidOperationException>(() => round.Resolve("B", 1, new[] { "B" }, x => true, c => 0, out _));
        Assert.Throws<InvalidOperationException>(() => after.FinishEvent());
        before.FinishEvent();
        Assert.That(after.Advance(s => new[] { s }, (s, e) => true, c => 0), Is.True);
        Assert.That(after.PendingSurvivor, Is.EqualTo("B"));
    }

    [Test]
    public void NestedPassCannotAdvanceWhileAnotherPassEvaluates()
    {
        var round = new MorningRoundPrototype<string>();
        round.TryPlan("A", true, 1, new FixedRandom(0));
        round.TryPlan("B", true, 1, new FixedRandom(0));
        var first = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A" }, 0);
        var second = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "B" }, 0);
        Assert.That(first.Advance(s =>
        {
            Assert.Throws<InvalidOperationException>(() => second.Advance(x => new[] { x }, (x, e) => true, c => 0));
            Assert.Throws<InvalidOperationException>(() => round.Resolve("B", 0, new[] { "B" }, x => true, c => 0, out _));
            return new[] { s };
        }, (s, e) => true, c => 0), Is.True);
        first.FinishEvent();
        Assert.That(second.Advance(s => new[] { s }, (s, e) => true, c => 0), Is.True);
    }

    [Test]
    public void OrderedPassOnlyLoadsPoolAtEachSurvivorsChosenTiming()
    {
        var round = new MorningRoundPrototype<string>();
        round.TryPlan("A", true, 2, new FixedRandom(0));
        round.TryPlan("B", true, 2, new FixedRandom(1));
        round.TryPlan("C", false, 2, new FixedRandom(0));
        var requests = new System.Collections.Generic.List<string>();
        string[] Pool(string survivor) { requests.Add(survivor); return new[] { survivor + " event" }; }
        var before = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A", "B", "C" }, 0);
        Assert.That(before.Advance(Pool, (s, e) => true, c => 0), Is.True);
        Assert.That(before.PendingSurvivor, Is.EqualTo("A"));
        before.FinishEvent();
        Assert.That(before.Advance(Pool, (s, e) => true, c => 0), Is.False);
        Assert.That(requests, Is.EqualTo(new[] { "A" }));
        var after = new MorningRoundPrototype<string>.OrderedPass(round, new[] { "A", "B", "C" }, 1);
        Assert.That(after.Advance(Pool, (s, e) => true, c => 0), Is.True);
        Assert.That(after.PendingSurvivor, Is.EqualTo("B"));
        after.FinishEvent();
        Assert.That(after.Advance(Pool, (s, e) => true, c => 0), Is.False);
        Assert.That(requests, Is.EqualTo(new[] { "A", "B" }));
    }

    [TestCase(true, Result.Selected)]
    [TestCase(false, Result.NoCandidate)]
    public void LaterSurvivorEvaluatesCandidatesAfterEarlierEventChangesState(bool stateAfterFirst, Result expected)
    {
        var round = new MorningRoundPrototype<string>();
        var random = new FixedRandom(0);
        round.TryPlan("A", true, 2, random);
        round.TryPlan("B", true, 2, random);
        var sharedState = !stateAfterFirst;
        Assert.That(round.Resolve("A", 0, new[] { "first" }, x => true, c => 0,
            selected => sharedState = stateAfterFirst, out _), Is.EqualTo(Result.Selected));
        var evaluations = 0;
        var result = round.Resolve("B", 0, new[] { "second" }, x =>
        {
            evaluations++;
            return sharedState;
        }, c => 0, out _);
        Assert.That(evaluations, Is.EqualTo(1));
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void EachSurvivorPlansOnceAndOnlyItsChosenTimingCanSelect()
    {
        var round = new MorningRoundPrototype<string>();
        var random = new FixedRandom(1);
        Assert.That(round.TryPlan("A", true, 2, random), Is.True);
        Assert.That(round.TryPlan("A", true, 2, random), Is.False);
        Assert.That(round.TryPlan("B", false, 2, random), Is.True);
        Assert.That(random.Calls, Is.EqualTo(1));
        Assert.That(round.Resolve("A", 0, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.WrongTiming));
        Assert.That(round.Resolve("B", 1, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.NoOccurrence));
        Assert.That(round.Resolve("A", 1, new[] { "ineligible", "event" }, x => x == "event", c => 0, out var chosen), Is.EqualTo(Result.Selected));
        Assert.That(chosen, Is.EqualTo("event"));
        Assert.That(round.Resolve("A", 1, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
    }

    [Test]
    public void EmptyPoolClosesOnlyThatSurvivorsAttemptWithoutAnotherSelection()
    {
        var round = new MorningRoundPrototype<string>();
        var random = new FixedRandom(0);
        round.TryPlan("A", true, 2, random);
        round.TryPlan("B", true, 2, random);
        Assert.That(round.Resolve("A", 0, new[] { "unavailable" }, x => false, c => throw new AssertionException("No candidate"), out _), Is.EqualTo(Result.NoCandidate));
        Assert.That(round.Resolve("A", 0, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
        Assert.That(round.Resolve("B", 0, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.Selected));
        Assert.That(random.Calls, Is.EqualTo(2));
        var nextMorning = new MorningRoundPrototype<string>();
        Assert.That(nextMorning.TryPlan("A", true, 2, random), Is.True);
    }

    [Test]
    public void NestedResolutionCannotSelectTheSameSurvivorTwice()
    {
        var round = new MorningRoundPrototype<string>();
        round.TryPlan("A", true, 1, new FixedRandom(0));
        var callbacks = 0;
        var result = round.Resolve("A", 0, new[] { "event" }, x => true, c => 0, selected =>
        {
            callbacks++;
            Assert.Throws<InvalidOperationException>(() =>
                round.Resolve("A", 0, new[] { "event" }, x => true, c => 0, out _));
        }, out _);
        Assert.That(result, Is.EqualTo(Result.Selected));
        Assert.That(callbacks, Is.EqualTo(1));
        Assert.That(round.Resolve("A", 0, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.AlreadyResolved));
    }

    [Test]
    public void InvalidSelectorDoesNotSilentlyConsumeTheAttempt()
    {
        var round = new MorningRoundPrototype<string>();
        round.TryPlan("A", true, 1, new FixedRandom(0));
        Assert.Throws<InvalidOperationException>(() => round.Resolve("A", 0, new[] { "event" }, x => true, c => 3, out _));
        Assert.That(round.Resolve("A", 0, new[] { "event" }, x => true, c => 0, out _), Is.EqualTo(Result.Selected));
    }
}
