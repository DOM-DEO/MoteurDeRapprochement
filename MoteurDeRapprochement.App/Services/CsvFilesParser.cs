using MoteurDeRapprochement.App.Models;
using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Services
{
    public class CsvFilesParser
    {
        public ParsingResult Parse(string filePath, TransactionSource source)
        {
            var result = new ParsingResult();

            if (!File.Exists(filePath))
            {
                result.Errors.Add(new ParsingError
                {
                    LineNumber = 0,
                    Line = "",
                    ErrorMessage = $"Fichier introuvable: {filePath}"
                });
                return result;
            }

            var lines = File.ReadAllLines(filePath);

            if (lines.Length == 0)
            {
                result.Errors.Add(new ParsingError
                {
                    LineNumber = 0,
                    Line = "",
                    ErrorMessage = "Fichier vide"
                });
                return result;
            }

            // Conformité en-tête
            var header = lines[0].Trim();
            if (string.IsNullOrWhiteSpace(header))
            {
                result.Errors.Add(new ParsingError
                {
                    LineNumber = 1,
                    Line = lines[0],
                    ErrorMessage = "En-tête de fichier vide ou manquante"
                });
                return result;
            }

            var headerParts = header.Split(',');
            if (headerParts.Length < 3)
            {
                result.Errors.Add(new ParsingError
                {
                    LineNumber = 1,
                    Line = lines[0],
                    ErrorMessage = "Colonne manquante dans l'en-tête"
                });
                return result;
            }

            int idCounter = 1;

            for (int i = 1; i < lines.Length; i++)
            {
                string Line = lines[i];

                if (string.IsNullOrWhiteSpace(Line))
                {
                    result.Errors.Add(new ParsingError
                    {
                        LineNumber = i + 1,
                        Line = Line,
                        ErrorMessage = "Ligne vide"
                    });
                    continue;
                }

                var parts = Line.Split(',');

                if (parts.Length < 3)
                {
                    result.Errors.Add(new ParsingError
                    {
                        LineNumber = i + 1,
                        Line = Line,
                        ErrorMessage = "Ligne incorrecte: Colonne manquante."
                    });
                    continue;
                }

                string dateStr = parts[0].Trim();
                string description = parts[1].Trim();
                string amountStr = parts[2].Trim();

                if (!DateTime.TryParseExact(dateStr, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                {
                    result.Errors.Add(new ParsingError
                    {
                        LineNumber = i + 1,
                        Line = Line,
                        ErrorMessage = $"Format de date incorrect: {dateStr}"
                    });
                    continue;
                }

                if (!decimal.TryParse(amountStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
                {
                    result.Errors.Add(new ParsingError
                    {
                        LineNumber = i + 1,
                        Line = Line,
                        ErrorMessage = $"Format du montant incorrect: {amountStr}"
                    });
                    continue;
                }

                result.Transactions.Add(new Transaction
                {
                    Id = idCounter++,
                    Date = date,
                    Description = description,
                    Amount = amount,
                    Source = source
                });
            }

            return result;
        }
    }
}
