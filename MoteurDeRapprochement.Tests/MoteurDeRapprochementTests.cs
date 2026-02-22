using Microsoft.VisualStudio.TestTools.UnitTesting;
using MoteurDeRapprochement.App.Models;
using MoteurDeRapprochement.App.Services;
using System;
using System.Collections.Generic;

namespace MoteurDeRapprochement.Tests
{
    [TestClass]
    public class MoteurDeRapprochementTests
    {
        private ReconciliationSettings _settings;
        private MoteurDeRapprochement.App.Services.MoteurDeRapprochement _engine;

        [TestInitialize]
        public void Setup()
        {
            _settings = new ReconciliationSettings
            {
                ToleranceDeJoursRegle2 = 1,
                ToleranceDeJoursRegle4 = 2,
                ToleranceDeMontant = 5.00m
            };
            _engine = new MoteurDeRapprochement.App.Services.MoteurDeRapprochement(_settings);
        }

        [TestMethod]
        public void ExactMatch_ShouldReturnScore100()
        {
            var bankTx = new Transaction { Id = 1, Date = DateTime.Parse("2026-02-20"), Amount = 100m };
            var accountingTx = new Transaction { Id = 10, Date = DateTime.Parse("2026-02-20"), Amount = 100m };

            var matches = _engine.Match(
                new List<Transaction> { bankTx },
                new List<Transaction> { accountingTx },
                out var ambiguous
            );

            Assert.AreEqual(1, matches.Count);
            Assert.AreEqual(100, matches[0].Score);
            Assert.AreEqual(MatchRule.ExactMatch, matches[0].RuleApplied);
            Assert.AreEqual(0, ambiguous.Count);
        }

        [TestMethod]
        public void AmountExact_DateTolerance_ShouldReturnScore85()
        {
            var bankTx = new Transaction { Id = 1, Date = DateTime.Parse("2026-02-20"), Amount = 100m };
            var accountingTx = new Transaction { Id = 10, Date = DateTime.Parse("2026-02-21"), Amount = 100m };

            var matches = _engine.Match(
                new List<Transaction> { bankTx },
                new List<Transaction> { accountingTx },
                out var ambiguous
            );

            Assert.AreEqual(1, matches.Count);
            Assert.AreEqual(85, matches[0].Score);
            Assert.AreEqual(MatchRule.AmountExact_DateTolerance1, matches[0].RuleApplied);
        }

        [TestMethod]
        public void AmbiguousCase_ShouldDetectAmbiguity()
        {
            var bankTx = new Transaction { Id = 1, Date = DateTime.Parse("2026-02-20"), Amount = 100m };
            var accountingTx1 = new Transaction { Id = 10, Date = DateTime.Parse("2026-02-20"), Amount = 100m };
            var accountingTx2 = new Transaction { Id = 11, Date = DateTime.Parse("2026-02-20"), Amount = 100m };

            var matches = _engine.Match(
                new List<Transaction> { bankTx },
                new List<Transaction> { accountingTx1, accountingTx2 },
                out var ambiguous
            );

            Assert.AreEqual(1, matches.Count);
            Assert.IsTrue(matches[0].IsAmbiguous);
            Assert.AreEqual(1, ambiguous.Count);
            Assert.AreEqual(1, ambiguous[0]);
        }
    }
}
