using System;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using C = Downfall.Survival.HideoutCommand;
using Step = Downfall.Survival.MorningThreeTimingDemo<string>.Step;

public sealed class HideoutSessionTests
{
    sealed class Rolls : Random
    {
        public int Occurrences;
        int timing;
        public override int Next(int maxValue)
        {
            if (maxValue == 100) Occurrences++;
            return maxValue == 3 ? timing++ % 3 : 0;
        }
    }

    static void Run(HideoutSession s, params C[] sequence)
    {
        foreach (var c in sequence)
            Assert.IsTrue(s.Try(c, s.Revision), c.ToString());
    }

    [Test]
    public void MapBlocksBehindItAndReturningDoesNotRedrawOrReuseOldButtons()
    {
        var rolls = new Rolls();
        using var s = new HideoutSession(rolls);
        Run(s,C.ReadReport,C.OpenMap,C.Kitchen,C.OpenMap);
        Assert.IsFalse(s.Try(C.BeginMeals,s.Revision));
        Run(s,C.CloseMap);
        Assert.IsTrue(s.InKitchen);
        Assert.IsFalse(s.Try(C.OpenMap,3));
        Run(s,C.OpenMap,C.LivingRoom);
        Assert.IsFalse(s.Try(C.BeginMeals,s.Revision));
        Assert.AreEqual(3,rolls.Occurrences);
        Assert.AreEqual(0,s.Roster[0].Hunger);
        s.Dispose();
        Assert.IsFalse(s.Try(C.OpenMap,s.Revision));
    }

    [Test]
    public void EachWindowStopsForAnEventAndRejectsReentry()
    {
        HideoutSession current = null;
        bool reentered = false;
        using var s = new HideoutSession(new Rolls(), id =>
        {
            reentered |= current.Try(C.BeginMeals,current.Revision);
            return new[] { "example" };
        });
        current = s;
        Run(s,C.ReadReport,C.OpenMap,C.Kitchen,C.BeginMeals);
        var ids = new[] {"SURV_RACHEL_LOPEZ","SURV_GAVIN_JACKSON","SURV_AUSTIN_WOOD"};
        for (int i = 0; i < 3; i++)
        {
            Assert.AreEqual(ids[i],s.Participant);
            Assert.IsTrue(s.Pending);
            foreach (C c in Enum.GetValues(typeof(C)))
                if (c != C.FinishEvent) Assert.IsFalse(s.Try(c,s.Revision));
            Run(s,C.FinishEvent);
            Assert.IsFalse(s.Try(C.FinishEvent,s.Revision));
            if (i == 0) Run(s,C.CloseMeals);
            if (i == 1) Run(s,C.Guard);
        }
        Assert.IsFalse(reentered);
        Run(s,C.Settle);
        Assert.AreEqual(DayPhase.Noon,s.Phase);
    }

    [TestCase(C.Rest)]
    [TestCase(C.Guard)]
    [TestCase(C.Talk)]
    public void DecisionRequiredAndOnlyOneRecipientCarriesOver(C action)
    {
        using var s = new HideoutSession();
        Run(s,C.ReadReport,C.OpenMap,C.Kitchen,C.BeginMeals);
        var id = s.Roster[2].Id;
        int rev = s.Revision;
        Assert.IsTrue(s.Try(C.Serve,rev,id));
        Assert.IsFalse(s.Try(C.Serve,rev,s.Roster[1].Id));
        Run(s,C.CloseMeals);
        Assert.IsFalse(s.Try(C.Serve,s.Revision,s.Roster[1].Id));
        Assert.IsFalse(s.Try(C.Advance,s.Revision));
        Assert.IsFalse(s.Try(C.Settle,s.Revision));
        Run(s,action);
        Assert.AreEqual(action,s.Action);
        Run(s,C.Settle,C.Advance,C.Advance,C.Advance);
        Assert.AreEqual(2,s.Day);
        Assert.AreEqual(4,s.Food);
        Assert.AreEqual(1,s.Roster[2].Hunger);
        Assert.AreEqual(-1,s.Roster[0].Hunger);
        Assert.AreEqual(true,s.Roster[2].ReceivedMealPreviousDay);
        Assert.AreEqual(false,s.Roster[0].ReceivedMealPreviousDay);
        Run(s,C.ReadReport);
        Assert.AreEqual(Step.FreeInteraction,s.Stage);
        Assert.IsNull(s.Action);
    }

    [Test]
    public void CampaignEndsWithoutOpeningAnotherReport()
    {
        using var s = new HideoutSession();
        for (int day = 1; day <= 25; day++)
            Run(s,C.ReadReport,C.OpenMap,C.Kitchen,C.BeginMeals,C.CloseMeals,C.Rest,
                C.Settle,C.Advance,C.Advance,C.Advance);
        Assert.IsTrue(s.Ended);
        Assert.AreEqual(25,s.Day);
        Assert.IsFalse(s.Try(C.ReadReport,s.Revision));
    }
}
