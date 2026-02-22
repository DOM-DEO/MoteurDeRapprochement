using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Models
{
    public class ParsingError
    {
        public int LineNumber { get; set; }
        public string ErrorMessage { get; set; }
        public string Line { get; set; }     
        public override string ToString()
        {
            return $"Ligne {LineNumber}: {ErrorMessage} | {Line}";
        }
    }
}
