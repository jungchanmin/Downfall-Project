using Downfall.FoodTransfer;
using Downfall.Time;
using NUnit.Framework;

public sealed class FoodTransferTests
{
    [Test]
    public void MorningToEveningFlowPreservesLocationAndQuantity()
    {
        var food = new FoodTransferPrototype();
        food.Allocate(DayPhase.Morning, 2);
        Assert.AreEqual(3, food.Storage);
        Assert.AreEqual(2, food.Personal);
        food.Depart(DayPhase.Noon);
        food.Allocate(DayPhase.Noon, 1);
        Assert.AreEqual(3, food.Storage);
        Assert.AreEqual(2, food.Personal);
        food.FindFood(DayPhase.Noon, 1);
        Assert.AreEqual(3, food.Storage);
        Assert.AreEqual(3, food.Personal);
        food.ConfirmReturn(DayPhase.Evening);
        Assert.AreEqual(6, food.Storage);
        Assert.AreEqual(0, food.Personal);
        Assert.IsFalse(food.Away);
        food.ConfirmReturn(DayPhase.Evening);
        Assert.AreEqual(6, food.Storage);
    }

    [Test]
    public void InvalidRequestsDoNotChangeFoodOrLocation()
    {
        var food = new FoodTransferPrototype();
        food.Allocate(DayPhase.Dawn, 1);
        food.Allocate(DayPhase.Morning, 0);
        food.Allocate(DayPhase.Morning, -1);
        food.Allocate(DayPhase.Morning, 6);
        food.FindFood(DayPhase.Noon, 1);
        food.Depart(DayPhase.Morning);
        food.ConfirmReturn(DayPhase.Evening);
        Assert.AreEqual(5, food.Storage);
        Assert.AreEqual(0, food.Personal);
        Assert.IsFalse(food.Away);
    }

    [Test]
    public void EveningAloneDoesNotReturnAwaySurvivor()
    {
        var food = new FoodTransferPrototype();
        food.Allocate(DayPhase.Morning, 2);
        food.Depart(DayPhase.Noon);
        food.ConfirmReturn(DayPhase.Noon);
        Assert.IsTrue(food.Away);
        Assert.AreEqual(3, food.Storage);
        Assert.AreEqual(2, food.Personal);
    }
}
