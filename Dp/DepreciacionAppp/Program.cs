using DepreciacionAppp.Domain;
using DepreciacionAppp.Util;
using System;

namespace DepreciacionAppp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Depreciación por Saldo Decreciente (Recursivo, OO) ===\n");

            // Entradas de usuario con validaciones simples
            Console.Write("Nombre del activo: ");
            string? name = Console.ReadLine();

            decimal V;
            while (true)
            {
                Console.Write("Valor inicial del activo ($): ");
                if (InputParser.TryParseDecimalFlexible(Console.ReadLine(), out V) && V >= 0m) break;
                Console.WriteLine("  ↳ Entrada inválida. Intenta de nuevo (ej: 1000 o 1000.00).");
            }

            decimal d;
            while (true)
            {
                Console.Write("Tasa de depreciación (% anual): ");
                if (InputParser.TryParseDecimalFlexible(Console.ReadLine(), out d) && d >= 0m && d <= 100m) break;
                Console.WriteLine("  ↳ Debe estar entre 0 y 100.");
            }

            int t;
            while (true)
            {
                Console.Write("Años transcurridos: ");
                if (int.TryParse(Console.ReadLine(), out t) && t >= 0) break;
                Console.WriteLine("  ↳ Los años deben ser un entero ≥ 0.");
            }

            // Modelo + servicio
            var asset = new Asset(string.IsNullOrWhiteSpace(name) ? "Activo" : name!, V);
            IDepreciationCalculator calculator = new DecliningBalanceCalculator();

            // Cálculo recursivo y salida con 2 decimales
            decimal finalValue = calculator.Compute(asset.InitialValue, d, t);
            Console.WriteLine($"\nValor de \"{asset.Name}\" después de {t} año(s): ${finalValue:F2}");

            // Nota corta para tu informe/captura
            Console.WriteLine("\nNota: Se usa caso base t = 0 → V, y caso recursivo V(t) = V(t-1) * (1 - d/100).");

            Console.ReadKey();
        }
    }
}