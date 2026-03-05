using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DepreciacionAppp.Domain
{

    public interface IDepreciationCalculator
    {
        /// <summary>
        /// Calcula el valor del activo al final del año t.
        /// </summary>
        /// <param name="initialValue">Valor inicial V</param>
        /// <param name="ratePercent">Tasa anual d en porcentaje [0,100]</param>
        /// <param name="years">Años transcurridos t (entero >= 0)</param>
        decimal Compute(decimal initialValue, decimal ratePercent, int years);
    }

}
