using System;
using Downfall.Check;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using Cmd = Downfall.Survival.HideoutCommand;
using Result = Downfall.Survival.DayOneSurvival.Outcome;

public class MealEditingTests
{
    sealed class Schedule : Random
    {
        public int Window;
        public override int Next(int maxValue) => maxValue == 3 ? Window : 0;
    }

    sealed class Dice : IDiceProvider
    {
        public int Value, Calls;
        public int RollD12() { Calls++; return Value; }
        public int RollD100() => 50;
    }

    static void Do(HideoutSession s, params Cmd[] sequence)
    {
        foreach (var command in sequence)
            Assert.IsTrue(s.Try(command,s.Revision),command.ToString());
    }

    static void Open(HideoutSession s) => Do(s,Cmd.ReadReport,Cmd.OpenMap,Cmd.Kitchen,Cmd.BeginMeals);
    static void Next(HideoutSession s) => Do(s,Cmd.Rest,Cmd.Settle,Cmd.Advance,Cmd.Advance,Cmd.Advance);

    [TestCase(-3)]
    [TestCase(-2)]
    public void UndoPreservesFirstMealAndRestoresExactHunger(int start)
    {
        var clock = new DayCycle();
        using var state = new DayOneSurvival(clock,3,start,9);
        var a = state.Survivors[0];
        var b = state.Survivors[1];
        Assert.AreEqual(Result.WrongPhase,state.UndoMeal(a.Id));
        clock.CompletePhase();
        Assert.AreEqual(Result.Success,state.ServeMeal(a.Id));
        Assert.AreEqual(Result.Success,state.ServeMeal(b.Id));
        Assert.AreEqual(10,b.Hunger);
        Assert.AreEqual(Result.Success,state.ServeMeal(a.Id));
        Assert.AreEqual(Result.Success,state.UndoMeal(b.Id));
        Assert.AreEqual(9,b.Hunger);
        Assert.AreEqual(Result.NoMealToUndo,state.UndoMeal(b.Id));
        Assert.AreEqual(Result.Success,state.UndoMeal(a.Id));
        Assert.AreEqual(start+2,a.Hunger);
        Assert.AreEqual(1,a.MealsToday);
        Assert.AreEqual(2,state.SharedFood);
        Assert.AreEqual(Result.Success,state.CompleteMeals());
        Assert.AreEqual(Result.MealDistributionClosed,state.UndoMeal(a.Id));
        for (int i=0;i<4;i++) clock.CompletePhase();
        Assert.AreEqual(true,a.ReceivedMealPreviousDay);
        Assert.AreEqual(false,b.ReceivedMealPreviousDay);
        Assert.AreEqual(0,a.MealsToday);
    }

    [Test]
    public void EmptyStoreRestoresOneUnitAndReassignsById()
    {
        var clock = new DayCycle();
        using var state = new DayOneSurvival(clock,1,0,0);
        clock.CompletePhase();
        var a = state.Survivors[0];
        var b = state.Survivors[1];
        Assert.AreEqual(Result.UnknownSurvivor,state.UndoMeal(new SurvivorId("none")));
        Assert.AreEqual(Result.Success,state.ServeMeal(a.Id));
        Assert.AreEqual(Result.InsufficientFood,state.ServeMeal(b.Id));
        Assert.AreEqual(0,b.Hunger);
        Assert.AreEqual(Result.Success,state.UndoMeal(a.Id));
        Assert.AreEqual(Result.Success,state.ServeMeal(b.Id));
        Assert.AreEqual(0,state.SharedFood);
        Assert.AreEqual(0,a.Hunger);
        Assert.AreEqual(2,b.Hunger);
    }

    [TestCase(6,true,"CanSuccessReceived")]
    [TestCase(6,false,"CanSuccessSkipped")]
    [TestCase(5,true,"CanFailureReceived")]
    [TestCase(5,false,"CanFailureSkipped")]
    public void CanReactionUsesFinalAllocationOnly(int roll,bool keep,string expected)
    {
        var dice = new Dice { Value = roll };
        using var s = HideoutSession.Playable(new Schedule(),dice);
        var r = s.Roster[0];
        Assert.AreEqual(true,r.ReceivedMealPreviousDay);
        Open(s);
        Assert.IsTrue(s.CanPending);
        Assert.IsNull(s.CanSuccessToday);
        Assert.IsFalse(s.Try(Cmd.Serve,s.Revision,r.Id));
        Assert.IsFalse(s.Try(Cmd.FinishEvent,s.Revision));
        Do(s,Cmd.ResolveCan);
        Assert.IsFalse(s.Try(Cmd.ResolveCan,s.Revision));
        Assert.AreEqual(1,dice.Calls);
        Do(s,Cmd.FinishEvent);
        Assert.AreEqual(5,s.Food);
        Assert.AreEqual(0,r.Hunger);
        Assert.IsTrue(s.Try(Cmd.Serve,s.Revision,r.Id));
        if (!keep) Assert.IsTrue(s.Try(Cmd.UndoMeal,s.Revision,r.Id));
        Assert.IsNull(s.Reaction(r.Id));
        Do(s,Cmd.CloseMeals);
        Assert.AreEqual(expected,s.Reaction(r.Id));
        Assert.IsFalse(s.Try(Cmd.UndoMeal,s.Revision,r.Id));
        Assert.IsTrue(s.Try(Cmd.MealReaction,s.Revision,r.Id));
        Assert.IsFalse(s.Try(Cmd.Rest,s.Revision));
        Do(s,Cmd.LeaveConversation);
        Next(s);
        Assert.AreEqual(keep,r.ReceivedMealPreviousDay);
        Assert.AreEqual(keep ? 1 : -1,r.Hunger);
        Assert.AreEqual(keep ? 4 : 5,s.Food);
        Assert.IsNull(s.CanSuccessToday);
        Open(s);
        Assert.IsFalse(s.Pending);
    }

    [TestCase(1,true)]
    [TestCase(2,false)]
    public void FirstDayWrongTimingThenPreviousMealRequired(int window,bool keep)
    {
        var schedule = new Schedule { Window = window };
        using var s = HideoutSession.Playable(schedule,new Dice());
        Open(s);
        var r = s.Roster[0];
        Assert.IsTrue(s.Try(Cmd.Serve,s.Revision,r.Id));
        int revision = s.Revision;
        if (!keep) Assert.IsTrue(s.Try(Cmd.UndoMeal,revision,r.Id));
        Do(s,Cmd.CloseMeals);
        Assert.IsFalse(s.Try(Cmd.UndoMeal,revision,r.Id));
        Assert.AreEqual(keep ? "Received" : null,s.Reaction(r.Id));
        Next(s);
        schedule.Window = 0;
        Open(s);
        Assert.AreEqual(keep,s.CanPending);
    }
}
