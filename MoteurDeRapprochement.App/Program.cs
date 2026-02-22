using MoteurDeRapprochement.App.Models;
using MoteurDeRapprochement.App.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MoteurDeRapprochement.App
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Moteur de rapprochement ===");

            string basePath = AppDomain.CurrentDomain.BaseDirectory;
            string bankFile = Path.Combine(basePath, "TransactionFiles", "bank.csv");
            string accountingFile = Path.Combine(basePath, "TransactionFiles", "accounting.csv");

            var parser = new CsvFilesParser();

            var bankFileParsingResult = parser.Parse(bankFile, TransactionSource.Bank);
            var accountingFileParsingResult = parser.Parse(accountingFile, TransactionSource.Accounting);

            Console.WriteLine($"Transactions bancaires recueillies: {bankFileParsingResult.Transactions.Count}");
            Console.WriteLine($"Transactions comptables recueillies: {accountingFileParsingResult.Transactions.Count}");

            if (bankFileParsingResult.Errors.Count > 0)
            {
                Console.WriteLine("\nErreurs contenues dans bank.csv:");
                foreach (var error in bankFileParsingResult.Errors)
                    Console.WriteLine(error);
            }

            if (accountingFileParsingResult.Errors.Count > 0)
            {
                Console.WriteLine("\nErreurs contenues dans accounting.csv:");
                foreach (var error in accountingFileParsingResult.Errors)
                    Console.WriteLine(error);
            }

            Console.WriteLine("\nParsing terminé.");

            var settingsLoader = new SettingsLoader();
            var settings = settingsLoader.Load();

            var engine = new MoteurDeRapprochement.App.Services.MoteurDeRapprochement(settings);
            var matches = engine.Match(bankFileParsingResult.Transactions, accountingFileParsingResult.Transactions, out var ambiguousBankIds);

            Console.WriteLine($"\nMatches trouvés: {matches.Count}");
            Console.WriteLine($"Cas ambigus: {ambiguousBankIds.Count}");

            var writer = new OutputWriter();
            Directory.CreateDirectory("outputFiles");

            writer.WriteMatches("outputFiles/matches.csv", matches);
            writer.WriteReport("outputFiles/report.txt", bankFileParsingResult.Transactions, accountingFileParsingResult.Transactions, matches, ambiguousBankIds);

            Console.WriteLine("Fichiers de sortie générés dans le dossier /outputFiles");
            Console.ReadKey();
        }
    }
}
