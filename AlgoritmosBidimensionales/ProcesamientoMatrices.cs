using System;

namespace AlgoritmosBidimensionales
{
    public class ProcesamientoMatrices
    {
        private int[,] matriz;
        private int filas;
        private int columnas;

        public void ConfigurarMatriz()
        {
            Console.Clear();
            Console.WriteLine("=== CONFIGURACIÓN DE MATRIZ ===");

            filas = SolicitarEnteroPositivo("Ingrese el número de filas: ");
            columnas = SolicitarEnteroPositivo("Ingrese el número de columnas: ");

            matriz = new int[filas, columnas];
        }

        public void IngresarValores()
        {
            Console.Clear();
            Console.WriteLine("=== INGRESO DE VALORES ===");
            Console.WriteLine($"Ingrese los valores para la matriz {filas}x{columnas}:\n");

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($"Matriz[{i},{j}]: ");
                    matriz[i, j] = SolicitarEntero($"Valor para posición [{i},{j}]: ");
                }
                Console.WriteLine();
            }
        }

        public void MostrarMatriz()
        {
            Console.Clear();
            Console.WriteLine($"=== MATRIZ {filas}x{columnas} ===");
            Console.WriteLine();


            Console.Write("       ");
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"Col {j,-4}");
            }
            Console.WriteLine();
            Console.Write("      ");
            Console.WriteLine(new string('=', columnas * 7));

            for (int i = 0; i < filas; i++)
            {
                Console.Write($"Fila {i} |");
                for (int j = 0; j < columnas; j++)
                {
                    Console.Write($" {matriz[i, j],5}");
                }
                Console.WriteLine(" |");
            }
            Console.WriteLine();
        }

        public void AnalizarMatriz()
        {
            if (matriz == null || matriz.Length == 0)
            {
                Console.WriteLine("Error: La matriz no ha sido inicializada.");
                return;
            }

            int maximo = matriz[0, 0];
            int minimo = matriz[0, 0];
            int sumaTotal = 0;

            var posMaximo = new Posicion(0, 0);
            var posMinimo = new Posicion(0, 0);


            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    int valor = matriz[i, j];
                    sumaTotal += valor;

                    if (valor > maximo)
                    {
                        maximo = valor;
                        posMaximo = new Posicion(i, j);
                    }

                    if (valor < minimo)
                    {
                        minimo = valor;
                        posMinimo = new Posicion(i, j);
                    }
                }
            }


            Console.WriteLine("=== ANÁLISIS DE LA MATRIZ ===");
            Console.WriteLine(new string('-', 40));
            Console.WriteLine($"Total de elementos: {filas * columnas}");
            Console.WriteLine($"Suma total: {sumaTotal}");
            Console.WriteLine($"Promedio: {(double)sumaTotal / (filas * columnas):F2}");
            Console.WriteLine();
            Console.WriteLine($"VALOR MÁXIMO:");
            Console.WriteLine($"  Valor: {maximo}");
            Console.WriteLine($"  Posición: Fila {posMaximo.Fila}, Columna {posMaximo.Columna}");
            Console.WriteLine();
            Console.WriteLine($"VALOR MÍNIMO:");
            Console.WriteLine($"  Valor: {minimo}");
            Console.WriteLine($"  Posición: Fila {posMinimo.Fila}, Columna {posMinimo.Columna}");
        }

        public void Ejecutar()
        {
            ConfigurarMatriz();
            IngresarValores();
            Console.WriteLine("\nPresione cualquier tecla para ver la matriz...");
            Console.ReadKey();
            MostrarMatriz();
            Console.WriteLine("\nPresione cualquier tecla para ver el análisis...");
            Console.ReadKey();
            AnalizarMatriz();
        }

        private int SolicitarEnteroPositivo(string mensaje)
        {
            int valor;
            do
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("Error: Ingrese un número entero positivo.");
            } while (true);
        }

        private int SolicitarEntero(string mensaje)
        {
            int valor;
            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Error: Ingrese un número entero válido: ");
            }
            return valor;
        }

        private class Posicion
        {
            public int Fila { get; set; }
            public int Columna { get; set; }

            public Posicion(int fila, int columna)
            {
                Fila = fila;
                Columna = columna;
            }
        }
    }
}