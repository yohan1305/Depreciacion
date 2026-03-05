using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DepreciacionAppp.Domain
{

    public static class Validator
    {
        public static void EnsureYearsNonNegative(int t)
        {
            if (t < 0)
                throw new ArgumentOutOfRangeException(nameof(t), "Los años no pueden ser negativos.");
        }

        public static void EnsureRateInRange(decimal d)
        {
            if (d < 0m || d > 100m)
                throw new ArgumentOutOfRangeException(nameof(d), "La tasa de depreciación debe estar entre 0 y 100.");
        }

        public static void EnsureInitialValueNonNegative(decimal V)
        {
            if (V < 0m)
                throw new ArgumentOutOfRangeException(nameof(V), "El valor inicial no puede ser negativo.");
        }

    }
}

