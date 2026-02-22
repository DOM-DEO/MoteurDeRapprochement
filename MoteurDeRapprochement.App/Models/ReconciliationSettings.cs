using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Models
{
    public class ReconciliationSettings
    {
        public int ToleranceDeJoursRegle2 { get; set; }
        public int ToleranceDeJoursRegle4 { get; set; }
        public decimal ToleranceDeMontant { get; set; }
    }
}
