using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoteurDeRapprochement.App.Models
{
    public enum MatchRule
    {
        ExactMatch,
        AmountExact_DateTolerance1,
        DateExact_AmountTolerance5,
        DateTolerance2_AmountTolerance5
    }
}
