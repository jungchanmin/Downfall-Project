using System.Linq;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

public sealed class DayOneSurvivalTests
{
    [Test]
    public void CompletedMealDistributionRejectsFurtherMealsAndResetsNextDay()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 3, -3, 0);
        Assert.That(survival.CompleteMeals(), Is.EqualTo(Outcome.WrongPhase));
        AdvanceTo(cycle, 1, DayPhase.Morning);
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
        Assert.That(survival.CompleteMeals(), Is.EqualTo(Outcome.Success));
        Assert.That(survival.CompleteMeals(), Is.EqualTo(Outcome.MealDistributionAlreadyCompleted));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.MealDistributionClosed));
        Assert.That(survival.ServeMeal(1), Is.EqualTo(Outcome.MealDistributionClosed));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.That(survival.Survivors[0].Hunger, Is.EqualTo(-1));
        AdvanceTo(cycle, 2, DayPhase.Morning);
        Assert.That(survival.MealsCompletedToday, Is.False);
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
    }

    [Test]
    public void MealDistributionCanBeCompletedWithoutFeedingAnyone()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 2, 0, 0);
        AdvanceTo(cycle, 1, DayPhase.Morning);
        Assert.That(survival.CompleteMeals(), Is.EqualTo(Outcome.Success));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.MealDistributionClosed));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.That(survival.Survivors[0].Hunger, Is.Zero);
        AdvanceTo(cycle, 2, DayPhase.Dawn);
        Assert.That(survival.Survivors[0].ReceivedMealPreviousDay, Is.False);
    }

    [Test]
    public void PreviousDayMealHistoryUsesInitialInputAndRollsOverPerSurvivor()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0, firstPreviousDayMeal: true);
        var first = survival.Survivors[0];
        var second = survival.Survivors[1];
        Assert.That(first.ReceivedMealPreviousDay, Is.True);
        Assert.That(second.ReceivedMealPreviousDay, Is.Null);

        AdvanceTo(cycle, 1, DayPhase.Morning);
        Assert.That(survival.ServeMeal(1), Is.EqualTo(Outcome.Success));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.InsufficientFood));
        Assert.That(first.ReceivedMealPreviousDay, Is.True, "Today's meal does not rewrite yesterday.");
        Assert.That(second.ReceivedMealPreviousDay, Is.Null);

        AdvanceTo(cycle, 2, DayPhase.Dawn);
        Assert.That(first.ReceivedMealPreviousDay, Is.False);
        Assert.That(second.ReceivedMealPreviousDay, Is.True);
        AdvanceTo(cycle, 3, DayPhase.Dawn);
        Assert.That(first.ReceivedMealPreviousDay, Is.False);
        Assert.That(second.ReceivedMealPreviousDay, Is.False);
    }

    [Test]
    public void MealExpeditionAndReturnContinueIntoDayTwo()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 5, 2, 0);
        var explorer = survival.Survivors[1];

        Assert.That(survival.Survivors[0].Hunger, Is.EqualTo(2), "Day 1 starts without Dawn decay.");
        cycle.CompletePhase(); // Morning
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
        Assert.That(survival.Survivors[0].Hunger, Is.EqualTo(4));
        Assert.That(survival.SupplyExpedition(1, 2), Is.EqualTo(Outcome.Success));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.That(explorer.PersonalFood, Is.EqualTo(2));
        Assert.That(explorer.Hunger, Is.Zero);

        cycle.CompletePhase(); // Noon
        Assert.That(survival.Depart(1), Is.EqualTo(Outcome.Success));
        Assert.That(survival.SupplyExpedition(1, 1), Is.EqualTo(Outcome.AwayFromHideout));
        Assert.That(survival.ServeMeal(1), Is.EqualTo(Outcome.AwayFromHideout));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.That(explorer.PersonalFood, Is.EqualTo(2));
        Assert.That(explorer.Hunger, Is.Zero);
        Assert.That(survival.FindFood(1, 1), Is.EqualTo(Outcome.Success));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
        Assert.That(explorer.PersonalFood, Is.EqualTo(3));
        Assert.That(survival.ConfirmReturn(1), Is.EqualTo(Outcome.WrongPhase));

        cycle.CompletePhase(); // Evening
        Assert.That(explorer.IsAway, Is.True, "Evening alone does not return the explorer.");
        Assert.That(survival.ConfirmReturn(1), Is.EqualTo(Outcome.Success));
        Assert.That(survival.ConfirmReturn(1), Is.EqualTo(Outcome.AlreadyAtHideout));
        Assert.That(survival.SharedFood, Is.EqualTo(5));
        Assert.That(explorer.PersonalFood, Is.Zero);
        Assert.That(explorer.IsAway, Is.False);

        AdvanceTo(cycle, 2, DayPhase.Dawn);
        Assert.That(survival.Survivors[0].Hunger, Is.EqualTo(3));
        Assert.That(explorer.Hunger, Is.EqualTo(-1));
    }

    [Test]
    public void InvalidMovesAndUnavailableMealLeaveStateIntact()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 1, 2, 0);
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.WrongPhase));
        AdvanceTo(cycle, 1, DayPhase.Morning);
        Assert.That(survival.SupplyExpedition(1, 0), Is.EqualTo(Outcome.InvalidQuantity));
        Assert.That(survival.SupplyExpedition(1, -1), Is.EqualTo(Outcome.InvalidQuantity));
        Assert.That(survival.SupplyExpedition(1, 2), Is.EqualTo(Outcome.InsufficientFood));
        Assert.That(survival.SupplyExpedition(1, 1), Is.EqualTo(Outcome.Success));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.InsufficientFood));

        AdvanceTo(cycle, 1, DayPhase.Noon);
        Assert.That(survival.FindFood(1, 1), Is.EqualTo(Outcome.AlreadyAtHideout));
        Assert.That(survival.SharedFood, Is.Zero);
        Assert.That(survival.Survivors[1].PersonalFood, Is.EqualTo(1));
        Assert.That(survival.Survivors[0].Hunger, Is.EqualTo(2));
    }

    [TestCase(-3, -1, 1)]
    [TestCase(-2, 0, 2)]
    public void NegativeHungerReceivesExtraMealUntilFirstPositiveResult(int initial, int afterFirst, int afterSecond)
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 4, initial, 0);
        var survivor = survival.Survivors[0];
        AdvanceTo(cycle, 1, DayPhase.Morning);

        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
        Assert.That(survivor.Hunger, Is.EqualTo(afterFirst));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
        Assert.That(survivor.Hunger, Is.EqualTo(afterSecond));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.MealLimitReached));
        Assert.That(survivor.Hunger, Is.EqualTo(afterSecond));
        Assert.That(survival.SharedFood, Is.EqualTo(2));
    }

    [Test]
    public void MealCapsHungerAndDailyLimitResetsAtDawn()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 3, 9, 10);
        var survivor = survival.Survivors[0];
        AdvanceTo(cycle, 1, DayPhase.Morning);

        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
        Assert.That(survivor.Hunger, Is.EqualTo(10));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.MealLimitReached));
        Assert.That(survival.ServeMeal(1), Is.EqualTo(Outcome.FullHungerOutsideDemoScope));
        Assert.That(survival.SharedFood, Is.EqualTo(2));

        AdvanceTo(cycle, 2, DayPhase.Morning);
        Assert.That(survivor.Hunger, Is.EqualTo(9));
        Assert.That(survival.ServeMeal(0), Is.EqualTo(Outcome.Success));
    }

    [Test]
    public void DawnIncludesAbsentSurvivorsAndClampsAtMinimum()
    {
        var cycle = new DayCycle();
        using var survival = new DayOneSurvival(cycle, 5, -3, 0);
        AdvanceTo(cycle, 1, DayPhase.Noon); // Skip Morning meals.
        Assert.That(survival.Depart(1), Is.EqualTo(Outcome.Success));
        AdvanceTo(cycle, 2, DayPhase.Dawn);

        Assert.That(survival.Survivors[0].Hunger, Is.EqualTo(-3));
        Assert.That(survival.Survivors[1].Hunger, Is.EqualTo(-1));
        Assert.That(survival.Survivors[1].IsAway, Is.True);
        cycle.CompletePhase(); // Morning does not apply Dawn decay again.
        Assert.That(survival.Survivors[1].Hunger, Is.EqualTo(-1));
        Assert.That(survival.ServeMeal(1), Is.EqualTo(Outcome.AwayFromHideout));
        Assert.That(survival.SharedFood, Is.EqualTo(5));
    }

    [Test]
    public void PrototypeSceneWiresSurvivalViewToDayCycleHost()
    {
        var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/DayOneSurvivalPrototype.unity");
        try
        {
            var views = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<DayOneSurvivalView>())
                .ToArray();

            Assert.That(views.Length, Is.EqualTo(1));
            Assert.That(views[0].GetComponent<DayCycleHost>(), Is.Not.Null);
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static void AdvanceTo(DayCycle cycle, int day, DayPhase phase)
    {
        while (cycle.CurrentDay < day || (cycle.CurrentDay == day && cycle.CurrentPhase < phase))
            Assert.That(cycle.CompletePhase(), Is.True);
        Assert.That(cycle.CurrentDay, Is.EqualTo(day));
        Assert.That(cycle.CurrentPhase, Is.EqualTo(phase));
    }
}
