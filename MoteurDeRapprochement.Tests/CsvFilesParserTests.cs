using System;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MoteurDeRapprochement.App.Models;
using MoteurDeRapprochement.App.Services;

namespace MoteurDeRapprochement.Tests
{
   
    [TestClass]
    public class CsvFilesParserTests
    {
        [TestMethod]
        public void Parse_ValidFile_ShouldReturnTransactions()
        {
            // Arrange
            string tempFile = Path.GetTempFileName();

            File.WriteAllText(tempFile,
@"Date,Description,Amount
2026-02-01,Amazon,-15.50
2026-02-02,Salary,2500.00
");

            var parser = new CsvFilesParser();

            // Act
            var result = parser.Parse(tempFile, TransactionSource.Bank);

            // Cleanup
            File.Delete(tempFile);

            // Assert
            Assert.AreEqual(2, result.Transactions.Count);
            Assert.AreEqual(0, result.Errors.Count);

            Assert.AreEqual(new DateTime(2026, 2, 1), result.Transactions[0].Date);
            Assert.AreEqual("Amazon", result.Transactions[0].Description);
            Assert.AreEqual(-15.50m, result.Transactions[0].Amount);
            Assert.AreEqual(TransactionSource.Bank, result.Transactions[0].Source);
        }

        [TestMethod]
        public void Parse_InvalidLine_ShouldReturnErrorAndSkipTransaction()
        {
            // Arrange
            string tempFile = Path.GetTempFileName();

            File.WriteAllText(tempFile,
@"Date,Description,Amount
2026-02-01,Amazon,-15.50
INVALID_DATE,Netflix,-12.99
2026-02-03,Car insurance,ABC
2026-02-04,Restaurant,-30.00
");

            var parser = new CsvFilesParser();

            // Act
            var result = parser.Parse(tempFile, TransactionSource.Accounting);

            // Cleanup
            File.Delete(tempFile);

            // Assert
            Assert.AreEqual(2, result.Transactions.Count); // lignes valides
            Assert.AreEqual(2, result.Errors.Count); // dates + montants non valides

            Assert.AreEqual("Format de date incorrect: INVALID_DATE", result.Errors[0].ErrorMessage);
            Assert.AreEqual("Format du montant incorrect: ABC", result.Errors[1].ErrorMessage);
        }
    }
}
