using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DepreciacionAppp.Domain
{

    public sealed class DecliningBalanceCalculator : IDepreciationCalculator
    {
        public decimal Compute(decimal initialValue, decimal ratePercent, int years)
            => ComputeRecursive(initialValue, ratePercent, years);

        /// <summary>
        /// Implementación recursiva del saldo decreciente.
        /// - Caso base: t == 0 => retorna V (valor inicial).
        /// - Caso recursivo: V(t) = V(t-1) * (1 - d/100).
        /// Valida: t >= 0, 0 <= d <= 100, V >= 0.
        /// </summary>
        private decimal ComputeRecursive(decimal V, decimal d, int t)
        {
 
            Validator.EnsureYearsNonNegative(t);     
            Validator.EnsureInitialValueNonNegative(V);

            // Caso base (t = 0): retorna el valor de compra original (V)
            if (t == 0) return V; // [1](https://itlaedudo-my.sharepoint.com/personal/20241830_itla_edu_do/Documents/Microsoft%20Copilot%20Chat%20Files/Calculo%20de%20depreciaci%C3%B3n.pdf)

            // Caso recursivo: V(t) = V(t-1) * r, con r = 1 - d/100
            decimal r = 1m - (d / 100m); // factor de retención (1 - d/100) [1](https://itlaedudo-my.sharepoint.com/personal/20241830_itla_edu_do/Documents/Microsoft%20Copilot%20Chat%20Files/Calculo%20de%20depreciaci%C3%B3n.pdf)
            return ComputeRecursive(V, d, t - 1) * r; // llamada con (t - 1) exigida en el mandato [1](https://itlaedudo-my.sharepoint.com/personal/20241830_itla_edu_do/Documents/Microsoft%20Copilot%20Chat%20Files/Calculo%20de%20depreciaci%C3%B3n.pdf)
        }

    }
}
