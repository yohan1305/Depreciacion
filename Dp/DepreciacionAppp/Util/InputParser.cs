using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DepreciacionAppp.Util
{

    public static class InputParser
    {
        /// <summary>
        /// Conversión flexible a decimal: permite coma o punto como separador.
        /// </summary>
        public static bool TryParseDecimalFlexible(string? text, out decimal value)
        {
            value = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;

   
            var normalized = text.Trim().Replace(',', '.');

            return decimal.TryParse(
                normalized,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out value
            );
        }
    }

}
