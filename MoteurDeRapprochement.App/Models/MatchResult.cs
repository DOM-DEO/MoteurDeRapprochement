using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Models
{
    public class MatchResult
    {
        public int BankId { get; set; }
        public int AccountingId { get; set; }
        public int Score { get; set; }
        public MatchRule RuleApplied { get; set; }
        public bool IsAmbiguous { get; set; }
    }
}
