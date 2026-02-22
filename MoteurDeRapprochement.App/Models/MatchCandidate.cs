using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Models
{
    public class MatchCandidate
    {
        public Transaction BankTransaction { get; set; }
        public Transaction AccountingTransaction { get; set; }
        public int Score { get; set; }
        public MatchRule RuleApplied { get; set; }
        public int DateDifferenceDays { get; set; }
        public decimal AmountDifference { get; set; }
    }
}
