using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Models
{
    public class ParsingResult
    {
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public List<ParsingError> Errors { get; set; } = new List<ParsingError>();
    }
}
