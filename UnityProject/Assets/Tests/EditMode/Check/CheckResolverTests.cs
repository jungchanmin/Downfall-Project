using NUnit.Framework;

namespace Downfall.Check.Tests
{
    public class CheckResolverTests
    {
        private sealed class FakeDice : IDiceProvider
        {
            private readonly int _d12;
            private readonly int _d100;
            public int D12Calls;
            public int D100Calls;
            public FakeDice(int d12 = 1, int d100 = 50) { _d12 = d12; _d100 = d100; }
            public int RollD12() { D12Calls++; return _d12; }
            public int RollD100() { D100Calls++; return _d100; }
        }

        [TestCase(DifficultyTier.VeryEasy, 7)]
        [TestCase(DifficultyTier.Easy, 9)]
        [TestCase(DifficultyTier.Normal, 11)]
        [TestCase(DifficultyTier.Hard, 13)]
        [TestCase(DifficultyTier.VeryHard, 15)]
        [TestCase(DifficultyTier.Impossible, 17)]
        public void DifficultyTableMatchesApprovedRequirements(DifficultyTier tier, int expected)
        {
            Assert.AreEqual(expected, DifficultyTable.GetRequirement(tier));
        }

        [TestCase(DifficultyTier.VeryEasy, 11 / 12.0)]
        [TestCase(DifficultyTier.Easy, 9 / 12.0)]
        [TestCase(DifficultyTier.Normal, 7 / 12.0)]
        [TestCase(DifficultyTier.Hard, 5 / 12.0)]
        [TestCase(DifficultyTier.VeryHard, 3 / 12.0)]
        [TestCase(DifficultyTier.Impossible, 1 / 12.0)]
        public void BaseSuccessRateWithSource5MatchesWikiTable(DifficultyTier tier, double expected)
        {
            double p = CheckResolver.BaseSuccessProbability(5, 0, DifficultyTable.GetRequirement(tier));
            Assert.AreEqual(expected, p, 1e-9);
        }

        [Test]
        public void SuccessWhenFinalEqualsRequirementAndMarginIsZero()
        {
            var r = CheckResolver.Resolve(new CheckRequest("Exploration", 5, 12), new FakeDice(d12: 7));
            Assert.AreEqual(12, r.FinalValue);
            Assert.IsTrue(r.Success);
            Assert.AreEqual(0, r.Margin);
            Assert.IsNull(r.FateOverrideRoll);
        }

        [Test]
        public void FailureHasNegativeMargin()
        {
            var r = CheckResolver.Resolve(new CheckRequest("Exploration", 5, 12), new FakeDice(d12: 4));
            Assert.IsFalse(r.Success);
            Assert.AreEqual(-3, r.Margin);
        }

        [Test]
        public void NaturalOneAndTwelveHaveNoSpecialMeaning()
        {
            Assert.IsTrue(CheckResolver.Resolve(new CheckRequest("x", 5, 17), new FakeDice(d12: 12)).Success);
            Assert.IsFalse(CheckResolver.Resolve(new CheckRequest("x", 5, 7), new FakeDice(d12: 1)).Success);
        }

        [Test]
        public void ModifierSumIsClampedToPlusMinusThree()
        {
            var mods = new[] { new CheckModifier("a", 2), new CheckModifier("b", 2), new CheckModifier("c", 2) };
            var r = CheckResolver.Resolve(new CheckRequest("x", 5, 15, mods), new FakeDice(d12: 5));
            Assert.AreEqual(6, r.RawModifierTotal);
            Assert.AreEqual(3, r.ModifierTotal);
            Assert.AreEqual(13, r.FinalValue);
            Assert.IsFalse(r.Success);
        }

        [Test]
        public void NegativeModifierSumIsClamped()
        {
            var mods = new[] { new CheckModifier("a", -5) };
            var r = CheckResolver.Resolve(new CheckRequest("x", 5, 9, mods), new FakeDice(d12: 7));
            Assert.AreEqual(-3, r.ModifierTotal);
            Assert.AreEqual(9, r.FinalValue);
            Assert.IsTrue(r.Success);
        }

        [Test]
        public void GuaranteedSuccessSkipsD12AndRollsFateOnly()
        {
            // 1 + 12 = 13 >= 7 : 어떤 눈이 나와도 성공
            var dice = new FakeDice(d100: 50);
            var r = CheckResolver.Resolve(new CheckRequest("x", 12, 7), dice);
            Assert.AreEqual(0, dice.D12Calls);
            Assert.AreEqual(1, dice.D100Calls);
            Assert.IsNull(r.Roll);
            Assert.IsNull(r.FinalValue);
            Assert.IsNull(r.Margin);
            Assert.IsTrue(r.Success);
            Assert.IsFalse(r.FateOverrideApplied);
        }

        [TestCase(1)]
        [TestCase(2)]
        public void GuaranteedSuccessFlipsToFailureOnFate1or2(int d100)
        {
            var r = CheckResolver.Resolve(new CheckRequest("x", 12, 7), new FakeDice(d100: d100));
            Assert.IsTrue(r.FateOverrideApplied);
            Assert.IsFalse(r.Success);
        }

        [Test]
        public void GuaranteedSuccessKeptOnFate3()
        {
            var r = CheckResolver.Resolve(new CheckRequest("x", 12, 7), new FakeDice(d100: 3));
            Assert.IsTrue(r.Success);
        }

        [TestCase(1)]
        [TestCase(2)]
        public void GuaranteedFailureFlipsToSuccessOnFate1or2(int d100)
        {
            // 12 + 0 + 0 = 12 < 17 : 불가능
            var dice = new FakeDice(d100: d100);
            var r = CheckResolver.Resolve(new CheckRequest("x", 0, 17), dice);
            Assert.AreEqual(0, dice.D12Calls);
            Assert.IsTrue(r.FateOverrideApplied);
            Assert.IsTrue(r.Success);
        }

        [Test]
        public void GuaranteedFailureKeptOnFate100()
        {
            var r = CheckResolver.Resolve(new CheckRequest("x", 0, 17), new FakeDice(d100: 100));
            Assert.IsFalse(r.Success);
        }

        [Test]
        public void UncertainCheckNeverRollsFate()
        {
            var dice = new FakeDice(d12: 6, d100: 1);
            var r = CheckResolver.Resolve(new CheckRequest("x", 5, 11), dice);
            Assert.AreEqual(0, dice.D100Calls);
            Assert.IsNull(r.FateOverrideRoll);
        }

        [Test]
        public void ModifierClampAffectsGuaranteedDetermination()
        {
            // Source 0, Req 13, raw mod +10 -> clamp +3 : max 15 >= 13, min 4 < 13 → 불확실
            var mods = new[] { new CheckModifier("a", 10) };
            var dice = new FakeDice(d12: 10, d100: 1);
            var r = CheckResolver.Resolve(new CheckRequest("x", 0, 13, mods), dice);
            Assert.AreEqual(0, dice.D100Calls);
            Assert.AreEqual(1, dice.D12Calls);
            Assert.IsTrue(r.Success);
        }

        [Test]
        public void FinalSuccessProbabilityAppliesFateRange()
        {
            Assert.AreEqual(0.98, CheckResolver.FinalSuccessProbability(12, 0, 7), 1e-9);
            Assert.AreEqual(0.02, CheckResolver.FinalSuccessProbability(0, 0, 17), 1e-9);
        }

        [Test]
        public void CompositeUsesFloorOfEqualWeightAverage()
        {
            Assert.AreEqual(5, CompositeSource.Calculate(7, 4));
            Assert.AreEqual(5, CompositeSource.Calculate(5));
            Assert.AreEqual(-1, CompositeSource.Calculate(-1, 0)); // floor(-0.5)
        }

        [Test]
        public void SameInputsAndRollsGiveSameResult()
        {
            var req = new CheckRequest("x", 4, DifficultyTier.Hard);
            var a = CheckResolver.Resolve(req, new FakeDice(d12: 8));
            var b = CheckResolver.Resolve(req, new FakeDice(d12: 8));
            Assert.AreEqual(a.FinalValue, b.FinalValue);
            Assert.AreEqual(a.Success, b.Success);
        }
    }
}
