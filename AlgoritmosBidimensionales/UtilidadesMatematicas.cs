using System;

namespace AlgoritmosBidimensionales
{
    public static class UtilidadesMatematicas
    {
        public static double CalcularPromedio(double[] valores)
        {
            if (valores == null || valores.Length == 0)
                return 0;

            double suma = 0;
            foreach (var valor in valores)
            {
                suma += valor;
            }
            return suma / valores.Length;
        }

        public static void MostrarSeparador(int longitud = 50)
        {
            Console.WriteLine(new string('=', longitud));
        }

        public static bool EsNumeroValido(string entrada, out double resultado)
        {
            return double.TryParse(entrada, out resultado) && resultado >= 0 && resultado <= 10;
        }
    }
}