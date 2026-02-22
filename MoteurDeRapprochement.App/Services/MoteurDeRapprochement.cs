using MoteurDeRapprochement.App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Services
{
    public class MoteurDeRapprochement
    {
        private readonly ReconciliationSettings _settings;

        public MoteurDeRapprochement(ReconciliationSettings settings)
        {
            _settings = settings;
        }

        public List<MatchResult> Match(List<Transaction> bankTransactions, List<Transaction> accountingTransactions, out List<int> ambiguousBankIds)
        {
            var results = new List<MatchResult>();
            ambiguousBankIds = new List<int>();

            // Pour garantir qu'une transaction comptable ne soit utilisée qu'une seule fois
            var usedAccountingIds = new HashSet<int>();

            // Tri stable pour garantir déterminisme
            var orderedBank = bankTransactions.OrderBy(t => t.Id).ToList();
            var orderedAccounting = accountingTransactions.OrderBy(t => t.Id).ToList();

            foreach (var bankTx in orderedBank)
            {
                var candidates = new List<MatchCandidate>();

                foreach (var accTx in orderedAccounting)
                {
                    if (usedAccountingIds.Contains(accTx.Id))
                        continue;

                    var candidate = EvaluateCandidate(bankTx, accTx);
                    if (candidate != null)
                        candidates.Add(candidate);
                }

                if (candidates.Count == 0)
                    continue;

                // Tri selon les règles demandées
                var bestCandidates = candidates
                    .OrderByDescending(c => c.Score)
                    .ThenBy(c => c.DateDifferenceDays)
                    .ThenBy(c => c.AmountDifference)
                    .ThenBy(c => c.AccountingTransaction.Id)
                    .ToList();

                // DEBUG - Log des cas ambigus

                bool ambiguousCases = bestCandidates.Count > 1 &&
                 bestCandidates[0].Score == bestCandidates[1].Score &&
                 bestCandidates[0].DateDifferenceDays == bestCandidates[1].DateDifferenceDays &&
                 bestCandidates[0].AmountDifference == bestCandidates[1].AmountDifference;

                if (ambiguousCases)
                {
                    Console.WriteLine($"\n[AMBIGU DETECTÉ] BankId {bankTx.Id}");
                    foreach (var candidate in candidates)
                    {
                        Console.WriteLine(
                            $"  -> AccountingId: {candidate.AccountingTransaction.Id} | " +
                            $"Score: {candidate.Score} | " +
                            $"DateDiff: {candidate.DateDifferenceDays } | " +
                            $"AmountDiff: {candidate.AmountDifference}"
                        );
                    }
                }

                // End of DEBUG - Log des cas ambigus

                var best = bestCandidates.First();

                // Détection ambiguïté
                bool ambiguous = bestCandidates.Count > 1 &&
                                 bestCandidates[0].Score == bestCandidates[1].Score &&
                                 bestCandidates[0].DateDifferenceDays == bestCandidates[1].DateDifferenceDays &&
                                 bestCandidates[0].AmountDifference == bestCandidates[1].AmountDifference;

                if (ambiguous)
                    ambiguousBankIds.Add(bankTx.Id);

                results.Add(new MatchResult
                {
                    BankId = bankTx.Id,
                    AccountingId = best.AccountingTransaction.Id,
                    Score = best.Score,
                    RuleApplied = best.RuleApplied,
                    IsAmbiguous = ambiguous
                });

                usedAccountingIds.Add(best.AccountingTransaction.Id);
            }

            return results;
        }

        private MatchCandidate EvaluateCandidate(Transaction bankTx, Transaction accTx)
        {
            int dateDiff = Math.Abs((bankTx.Date - accTx.Date).Days);
            decimal amountDiff = Math.Abs(bankTx.Amount - accTx.Amount);

            // Rule 1: exact match
            if (bankTx.Date == accTx.Date && bankTx.Amount == accTx.Amount)
            {
                return new MatchCandidate
                {
                    BankTransaction = bankTx,
                    AccountingTransaction = accTx,
                    Score = 100,
                    RuleApplied = MatchRule.ExactMatch,
                    DateDifferenceDays = dateDiff,
                    AmountDifference = amountDiff
                };
            }

            // Rule 2: amount exact, date ±1
            //if (bankTx.Amount == accTx.Amount && dateDiff <= 1)
            if (bankTx.Amount == accTx.Amount && dateDiff <= _settings.ToleranceDeJoursRegle2)
            {
                return new MatchCandidate
                {
                    BankTransaction = bankTx,
                    AccountingTransaction = accTx,
                    Score = 85,
                    RuleApplied = MatchRule.AmountExact_DateTolerance1,
                    DateDifferenceDays = dateDiff,
                    AmountDifference = amountDiff
                };
            }

            // Rule 3: date exact, amount ±5
            //if (bankTx.Date == accTx.Date && amountDiff <= 5.00m)
            if (bankTx.Date == accTx.Date && amountDiff <= _settings.ToleranceDeMontant)
            {
                return new MatchCandidate
                {
                    BankTransaction = bankTx,
                    AccountingTransaction = accTx,
                    Score = 70,
                    RuleApplied = MatchRule.DateExact_AmountTolerance5,
                    DateDifferenceDays = dateDiff,
                    AmountDifference = amountDiff
                };
            }

            // Rule 4: date ±2, amount ±5
            //if (dateDiff <= 2 && amountDiff <= 5.00m)
            if (dateDiff <= _settings.ToleranceDeJoursRegle4 && amountDiff <= _settings.ToleranceDeMontant)
            {
                return new MatchCandidate
                {
                    BankTransaction = bankTx,
                    AccountingTransaction = accTx,
                    Score = 55,
                    RuleApplied = MatchRule.DateTolerance2_AmountTolerance5,
                    DateDifferenceDays = dateDiff,
                    AmountDifference = amountDiff
                };
            }

            return null;
        }
    }
}
