using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MoteurDeRapprochement.App.Models;

namespace MoteurDeRapprochement.App.Services
{
    public class OutputWriter
    {
        public void WriteMatches(string filePath, List<MatchResult> matches)
        {
            var sb = new StringBuilder();
            sb.AppendLine("BankId,AccountingId,Score,RuleApplied");
            foreach (var match in matches)
                sb.AppendLine($"{match.BankId},{match.AccountingId},{match.Score},{match.RuleApplied}");
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void WriteReport(string filePath, List<Transaction> bankTransactions, List<Transaction> accountingTransactions,
    List<MatchResult> matches, List<int> ambiguousBankIds)
        {
            var sb = new StringBuilder();

            int totalBank = bankTransactions.Count;
            int totalAccounting = accountingTransactions.Count;
            int matchedCount = matches.Count;

            var matchedBankIds = new HashSet<int>(matches.Select(m => m.BankId));
            var matchedAccountingIds = new HashSet<int>(matches.Select(m => m.AccountingId));

            int nonMatchedBank = totalBank - matchedBankIds.Count;
            int nonMatchedAccounting = totalAccounting - matchedAccountingIds.Count;

            int weakMatches = matches.Count(m => m.Score < 85);

            // Calcul des taux de rapprochement (%)
            double bankRate = totalBank == 0 ? 0 : (double)matchedCount / totalBank * 100;
            double accountingRate = totalAccounting == 0 ? 0 : (double)matchedCount / totalAccounting * 100;

            // Répartition par règle
            var ruleGroups = matches
                .GroupBy(m => m.RuleApplied)
                .ToDictionary(g => g.Key, g => g.Count());

            sb.AppendLine("=== RAPPORT DE RAPPROCHEMENT ===");
            sb.AppendLine();
            sb.AppendLine("--- VOLUMETRIE ---");
            sb.AppendLine($"Nb total transactions banque : {totalBank}");
            sb.AppendLine($"Nb total transactions compta : {totalAccounting}");
            sb.AppendLine($"Nb matchés : {matchedCount}");
            sb.AppendLine($"Nb non matchés banque : {nonMatchedBank}");
            sb.AppendLine($"Nb non matchés compta : {nonMatchedAccounting}");
            sb.AppendLine($"Taux de rapprochement banque : {bankRate:F2} %");
            sb.AppendLine($"Taux de rapprochement compta : {accountingRate:F2} %");
            sb.AppendLine();
            sb.AppendLine("--- QUALITE DES MATCHS ---");
            foreach (var rule in ruleGroups)
                sb.AppendLine($"{rule.Key} : {rule.Value}");
            sb.AppendLine();
            sb.AppendLine($"Nb matchs faibles (Score < 85) : {weakMatches}");
            sb.AppendLine($"Nb matchs ambigus : {ambiguousBankIds.Count}");
            sb.AppendLine();
            sb.AppendLine("--- CAS AMBIGUS ---");
            if (ambiguousBankIds.Count == 0)
                sb.AppendLine("None");
            else
                foreach (var id in ambiguousBankIds)
                    sb.AppendLine($"BankId: {id}");
            sb.AppendLine();
            sb.AppendLine("--- NON MATCHES BANQUE ---");
            foreach (var id in bankTransactions.Where(t => !matchedBankIds.Contains(t.Id)).Select(t => t.Id))
                sb.AppendLine(id.ToString());
            sb.AppendLine();
            sb.AppendLine("--- NON MATCHES COMPTA ---");
            foreach (var id in accountingTransactions.Where(t => !matchedAccountingIds.Contains(t.Id)).Select(t => t.Id))
                sb.AppendLine(id.ToString());

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

    }
}
