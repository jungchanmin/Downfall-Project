using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using C = Downfall.Survival.HideoutCommand;

public class ExpeditionTests
{
    static void Do(HideoutSession s, C c, int index = 0)
    {
        Assert.IsTrue(s.Try(c, s.Revision, s.Roster[index].Id), c.ToString());
    }

    static void Meals(HideoutSession s)
    {
        Do(s, C.ReadReport);
        Do(s, C.OpenMap);
        Do(s, C.Kitchen);
        Do(s, C.BeginMeals);
    }

    [TestCase("")]
    [TestCase("0"), TestCase("1"), TestCase("2")]
    [TestCase("01"), TestCase("02"), TestCase("10"), TestCase("12"), TestCase("20"), TestCase("21")]
    [TestCase("012"), TestCase("021"), TestCase("102"), TestCase("120"), TestCase("201"), TestCase("210")]
    public void EveryOrderedPartyCanLeaveWithoutSupplies(string order)
    {
        using var s = new HideoutSession();
        Meals(s);
        Do(s, C.CloseMeals);
        foreach (var id in order) Do(s, C.Join, id - '0');
        Do(s, C.Guard);
        Do(s, C.Settle);
        Assert.AreEqual(DayPhase.Noon, s.Phase);
        for (int i = 0; i < 3; ++i)
            Assert.AreEqual(order.Contains(i.ToString()), s.Roster[i].IsAway);
        Assert.AreEqual(order.Length > 0, s.ExpeditionId.HasValue);
        if (order.Length > 0)
        {
            Assert.IsFalse(s.Try(C.Advance, s.Revision));
            int finder = order.Contains("1") ? 1 : order[0] - '0';
            Assert.AreSame(s.Roster[finder], s.Finder);
            int revision = s.Revision;
            Do(s, C.Discover);
            Assert.IsFalse(s.Try(C.Discover, revision));
            Assert.IsFalse(s.Try(C.Discover, s.Revision));
            for (int i = 0; i < 3; ++i) Assert.AreEqual(i == finder ? 1 : 0, s.Roster[i].PersonalFood);
        }
        else Assert.IsFalse(s.Try(C.Discover, s.Revision));
        Assert.AreEqual(5, s.Food);
        int old = s.Revision;
        Do(s, C.Advance);
        Assert.AreEqual(DayPhase.Evening, s.Phase);
        Assert.IsFalse(s.Try(C.Advance, old));
        Assert.AreEqual(order.Length == 0 ? 5 : 6, s.Food);
        Assert.AreEqual(order.Length, s.Receipt?.Entries.Count ?? 0);
        for (int i = 0; i < order.Length; ++i)
            Assert.AreEqual(s.Roster[order[i]-'0'].Id, s.Receipt.Entries[i].Id);
        foreach (var p in s.Roster)
        {
            Assert.IsFalse(p.IsAway);
            Assert.AreEqual(0, p.PersonalFood);
        }
    }

    [Test]
    public void MixedPartyReturnsTogetherOnceAndOldCommandsCannotAffectNewRun()
    {
        using var s = new HideoutSession();
        System.Guid? last = null;
        int stale = -1;
        for (int day = 1; day <= 25; day++)
        {
            Meals(s);
            Do(s, C.CloseMeals);
            Do(s, C.Join, 2);
            Do(s, C.Join, 0);
            Do(s, C.Pack, 0);
            Do(s, C.Pack, 2);
            Do(s, C.Rest);
            Do(s, C.Settle);
            Assert.AreNotEqual(last, s.ExpeditionId);
            last = s.ExpeditionId;
            Assert.IsFalse(s.Try(C.Discover, stale));
            stale = s.Revision;
            Do(s, C.Discover);
            Do(s, C.Advance);
            Assert.AreEqual(2, s.Receipt.Entries[0].Returned);
            Assert.AreEqual(1, s.Receipt.Entries[1].Returned);
            Assert.AreEqual(5 + day, s.Food);
            Do(s, C.Advance);
            Do(s, C.Advance);
        }
        Assert.IsTrue(s.Ended);
        Assert.AreEqual(25, s.Day);
        Assert.IsFalse(s.Try(C.Advance, s.Revision));
    }

    [Test]
    public void EmptyStockStillAllowsDepartureAndRejectsExtraPack()
    {
        using var s = new HideoutSession();
        Meals(s);
        Do(s, C.CloseMeals);
        Do(s, C.Join);
        Do(s, C.Join, 2);
        for (int i = 0; i < 5; i++) Do(s, C.Pack);
        var before = s.Revision;
        Assert.IsFalse(s.Try(C.Pack, before, s.Roster[2].Id));
        Assert.IsFalse(s.Try(C.Unpack, before, s.Roster[2].Id));
        Assert.IsFalse(s.Try(C.Join, before, s.Roster[2].Id));
        Assert.AreEqual(before, s.Revision);
        Assert.AreEqual(0, s.Food);
        Do(s, C.Rest);
        Do(s, C.Settle);
        Do(s, C.Discover);
        Do(s, C.Advance);
        Assert.AreEqual(6, s.Food);
    }

    [Test]
    public void CancelRejoinReturnAndCarryOnlyMealHistory()
    {
        using var s = new HideoutSession();
        Meals(s);
        Assert.IsFalse(s.Try(C.Join, s.Revision, s.Roster[1].Id));
        Do(s, C.Serve);
        Do(s, C.CloseMeals);
        Do(s, C.MealReaction);
        Assert.IsFalse(s.Try(C.Join, s.Revision, s.Roster[1].Id));
        Do(s, C.LeaveConversation);
        Do(s, C.Join, 1);
        Do(s, C.Pack, 1);
        Do(s, C.Pack, 1);
        Do(s, C.Unpack, 1);
        Assert.AreEqual(3, s.Food);
        Do(s, C.Remove, 1);
        Assert.AreEqual(4, s.Food);
        Assert.AreEqual(0, s.Roster[1].Packed);
        Assert.IsFalse(s.Try(C.Remove, s.Revision, s.Roster[1].Id));
        Assert.IsFalse(s.Try(C.UndoMeal, s.Revision, s.Roster[0].Id));
        Do(s, C.Rest);
        Do(s, C.Join, 1);
        Do(s, C.Pack, 1);
        Do(s, C.Pack, 1);
        Do(s, C.Settle);
        Assert.IsFalse(s.Try(C.Pack, s.Revision, s.Roster[1].Id));
        Do(s, C.Discover);
        Assert.AreEqual(2, s.Food);
        Assert.AreEqual(3, s.Roster[1].PersonalFood);
        Do(s, C.Advance);
        var receipt = s.Receipt;
        Assert.AreEqual(2, receipt.Before);
        Assert.AreEqual(5, receipt.After);
        Assert.AreEqual(2, receipt.Entries[0].Packed);
        Assert.AreEqual(1, receipt.Entries[0].Found);
        Assert.AreEqual(3, receipt.Entries[0].Returned);
        Do(s, C.Advance);
        Do(s, C.Advance);
        Assert.AreEqual(2, s.Day);
        Assert.IsNull(s.Receipt);
        Assert.IsEmpty(s.Party);
        Assert.AreEqual(5, s.Food);
        Assert.IsTrue(s.Roster[0].ReceivedMealPreviousDay);
        Assert.IsFalse(s.Roster[1].ReceivedMealPreviousDay);
    }
}
