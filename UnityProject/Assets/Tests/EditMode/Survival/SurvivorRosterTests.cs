using System;
using System.Linq;
using Downfall.Survival;
using Downfall.Time;
using NUnit.Framework;
using Outcome = Downfall.Survival.DayOneSurvival.Outcome;

public sealed class SurvivorRosterTests
{
    // Test keys only. Permanent IDs and character starting stats are not assigned here.
    private static readonly SurvivorId Rachel = new SurvivorId("test-r");
    private static readonly SurvivorId Gavin = new SurvivorId("test-g");
    private static readonly SurvivorId Austin = new SurvivorId("test-o");

    private static SurvivorStart[] Trio() => new[]
    {
        new SurvivorStart(new SurvivorDefinition(Gavin, "가빈 잭슨"), 2, false),
        new SurvivorStart(new SurvivorDefinition(Rachel, "레이첼 로페즈"), 0, true),
        new SurvivorStart(new SurvivorDefinition(Austin, "오스틴 우드"), -2)
    };

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [TestCase(" key")]
    [TestCase("key ")]
    public void RejectsAmbiguousKeys(string key) =>
        Assert.Throws<ArgumentException>(() => new SurvivorId(key));

    [Test]
    public void MissingAndDuplicateMembersAreRejected()
    {
        var cycle = new DayCycle();
        var first = Trio()[0];
        Assert.Throws<ArgumentException>(() => new SurvivorDefinition(default, "invalid"));
        Assert.Throws<ArgumentException>(() => new SurvivorDefinition(Gavin, " "));
        Assert.Throws<ArgumentNullException>(() => new SurvivorStart(null, 0));
        Assert.Throws<ArgumentNullException>(() => new DayOneSurvival(cycle, 1, null));
        Assert.Throws<ArgumentException>(() => new DayOneSurvival(cycle, 1, Array.Empty<SurvivorStart>()));
        Assert.Throws<ArgumentException>(() => new DayOneSurvival(cycle, 1, new[] { first, null }));
        var duplicate = new SurvivorStart(new SurvivorDefinition(new SurvivorId("test-g"), "another name"), 1);
        Assert.Throws<ArgumentException>(() => new DayOneSurvival(cycle, 1, new[] { first, duplicate }));
    }

    [Test]
    public void RosterOrderIsStableAndDisplayNamesNeedNotBeUnique()
    {
        var cycle = new DayCycle();
        var inputs = Trio();
        inputs[2] = new SurvivorStart(new SurvivorDefinition(Austin, inputs[0].Definition.Name), 0);
        using var game = new DayOneSurvival(cycle, 2, inputs);
        Array.Reverse(inputs);
        Assert.That(game.Survivors.Select(s => s.Id), Is.EqualTo(new[] { Gavin, Rachel, Austin }));
        Assert.That(game.TryGetSurvivor(new SurvivorId("test-o"), out var target), Is.True);
        Assert.That(target, Is.SameAs(game.Survivors[2]));
        cycle.CompletePhase();
        Assert.That(game.ServeMeal(Austin), Is.EqualTo(Outcome.Success));
        Assert.That(target.Hunger, Is.EqualTo(2));
        Assert.That(game.ServeMeal(Gavin), Is.EqualTo(Outcome.Success));
        Assert.That(game.Survivors[0].Hunger, Is.EqualTo(4));
    }

    [TestCase(true)]
    [TestCase(false)]
    public void MealHistoryAndHungerStayWithTheSameSurvivor(bool serve)
    {
        var cycle = new DayCycle();
        var start = Trio();
        using var game = new DayOneSurvival(cycle, 5, start);
        Assert.That(game.Survivors.Select(s => s.ReceivedMealPreviousDay), Is.EqualTo(new bool?[] { false, true, null }));
        var card = game.Survivors.OrderByDescending(s => s.Name).Single(s => s.Id == Rachel);
        cycle.CompletePhase();
        if (serve) Assert.That(game.ServeMeal(card.Id), Is.EqualTo(Outcome.Success));
        Assert.That(game.CompleteMeals(), Is.EqualTo(Outcome.Success));
        Assert.That(game.ServeMeal(Rachel), Is.EqualTo(Outcome.MealDistributionClosed));
        for (int i = 0; i < 4; i++) cycle.CompletePhase();
        Assert.That(cycle.CurrentDay, Is.EqualTo(2));
        Assert.That(game.Survivors.Select(s => s.ReceivedMealPreviousDay), Is.EqualTo(new bool?[] { false, serve, false }));
        Assert.That(card.Hunger, Is.EqualTo(serve ? 1 : -1));
        Assert.That(game.SharedFood, Is.EqualTo(serve ? 4 : 5));
        Assert.That(start[1].Hunger, Is.Zero);
        Assert.That(start[1].PreviousDayMeal, Is.True);
    }

    [Test]
    public void UnknownTargetsDoNotChangeState()
    {
        var cycle = new DayCycle();
        using var game = new DayOneSurvival(cycle, 5, Trio());
        cycle.CompletePhase();
        foreach (var id in new[] { default(SurvivorId), new SurvivorId("test-R") })
        {
            Assert.That(game.TryGetSurvivor(id, out var member), Is.False);
            Assert.That(member, Is.Null);
            Assert.That(game.ServeMeal(id), Is.EqualTo(Outcome.UnknownSurvivor));
            Assert.That(game.SupplyExpedition(id, 2), Is.EqualTo(Outcome.UnknownSurvivor));
            Assert.That(game.Depart(id), Is.EqualTo(Outcome.UnknownSurvivor));
            Assert.That(game.FindFood(id, 1), Is.EqualTo(Outcome.UnknownSurvivor));
            Assert.That(game.ConfirmReturn(id), Is.EqualTo(Outcome.UnknownSurvivor));
        }
        Assert.That(game.SharedFood, Is.EqualTo(5));
        Assert.That(game.Survivors.Select(s => s.Hunger), Is.EqualTo(new[] { 2, 0, -2 }));
        Assert.That(game.Survivors.All(s => !s.IsAway && s.PersonalFood == 0), Is.True);
    }

    [Test]
    public void ThirdMemberOwnsTheirSuppliesAndReturnsExactlyOnce()
    {
        var cycle = new DayCycle();
        using var game = new DayOneSurvival(cycle, 5, Trio());
        cycle.CompletePhase();
        Assert.That(game.SupplyExpedition(Austin, 2), Is.EqualTo(Outcome.Success));
        cycle.CompletePhase();
        Assert.That(game.Depart(Austin), Is.EqualTo(Outcome.Success));
        Assert.That(game.SupplyExpedition(Austin, 1), Is.EqualTo(Outcome.AwayFromHideout));
        Assert.That(game.FindFood(Austin, 1), Is.EqualTo(Outcome.Success));
        Assert.That(game.Survivors.Select(s => s.PersonalFood), Is.EqualTo(new[] { 0, 0, 3 }));
        cycle.CompletePhase();
        Assert.That(game.ConfirmReturn(Austin), Is.EqualTo(Outcome.Success));
        Assert.That(game.ConfirmReturn(Austin), Is.EqualTo(Outcome.AlreadyAtHideout));
        Assert.That(game.SharedFood, Is.EqualTo(6));
    }
}
