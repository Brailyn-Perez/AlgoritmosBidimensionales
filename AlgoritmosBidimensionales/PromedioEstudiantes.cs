using System;

namespace AlgoritmosBidimensionales
{
    public class PromedioEstudiantes
    {
        private double[,] calificaciones;
        private int cantidadEstudiantes;
        private int cantidadAsignaturas;

        public PromedioEstudiantes(int estudiantes = 4, int asignaturas = 3)
        {
            cantidadEstudiantes = estudiantes;
            cantidadAsignaturas = asignaturas;
            calificaciones = new double[estudiantes, asignaturas];
        }

        public void IngresarCalificaciones()
        {
            Console.Clear();
            Console.WriteLine("=== INGRESO DE CALIFICACIONES ===");
            Console.WriteLine($"Ingrese calificaciones para {cantidadEstudiantes} estudiantes y {cantidadAsignaturas} asignaturas\n");

            string[] nombresAsignaturas = { "Matemáticas", "Ciencias", "Lenguaje" };

            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                Console.WriteLine($"\n--- ESTUDIANTE {i + 1} ---");
                for (int j = 0; j < cantidadAsignaturas; j++)
                {
                    Console.Write($"  {nombresAsignaturas[j]}: ");
                    double calificacion;
                    while (!double.TryParse(Console.ReadLine(), out calificacion) || calificacion < 0 || calificacion > 10)
                    {
                        Console.Write("  Ingrese una calificación válida (0-10): ");
                    }
                    calificaciones[i, j] = calificacion;
                }
            }
        }

        public void CalcularPromedios()
        {
            Console.Clear();
            Console.WriteLine("=== RESULTADOS - PROMEDIOS ===");
            Console.WriteLine();


            Console.WriteLine("PROMEDIO POR ESTUDIANTE:");
            Console.WriteLine(new string('-', 30));

            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                double sumaEstudiante = 0;
                Console.Write($"Estudiante {i + 1}: ");

                for (int j = 0; j < cantidadAsignaturas; j++)
                {
                    sumaEstudiante += calificaciones[i, j];
                    Console.Write($"{calificaciones[i, j]:F1}");
                    if (j < cantidadAsignaturas - 1) Console.Write(" | ");
                }

                double promedioEstudiante = sumaEstudiante / cantidadAsignaturas;
                Console.WriteLine($"  → Promedio: {promedioEstudiante:F2}");
            }

            Console.WriteLine();


            Console.WriteLine("PROMEDIO POR ASIGNATURA:");
            Console.WriteLine(new string('-', 30));

            string[] nombresAsignaturas = { "Matemáticas", "Ciencias", "Lenguaje" };

            for (int j = 0; j < cantidadAsignaturas; j++)
            {
                double sumaAsignatura = 0;

                for (int i = 0; i < cantidadEstudiantes; i++)
                {
                    sumaAsignatura += calificaciones[i, j];
                }

                double promedioAsignatura = sumaAsignatura / cantidadEstudiantes;
                Console.WriteLine($"{nombresAsignaturas[j],-12}: {promedioAsignatura:F2}");
            }
        }

        public void MostrarMatrizCalificaciones()
        {
            Console.WriteLine("\nMATRIZ DE CALIFICACIONES:");
            Console.WriteLine(new string('-', 50));

            string[] encabezados = { "Estudiante", "Matemáticas", "Ciencias", "Lenguaje" };

            // Encabezados
            foreach (var encabezado in encabezados)
            {
                Console.Write($"{encabezado,-12}");
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', 50));

            // Datos
            for (int i = 0; i < cantidadEstudiantes; i++)
            {
                Console.Write($"Estudiante {i + 1,-3}");
                for (int j = 0; j < cantidadAsignaturas; j++)
                {
                    Console.Write($"{calificaciones[i, j],-12:F1}");
                }
                Console.WriteLine();
            }
        }

        public void Ejecutar()
        {
            IngresarCalificaciones();
            Console.WriteLine("\nPresione cualquier tecla para ver los resultados...");
            Console.ReadKey();
            CalcularPromedios();
            MostrarMatrizCalificaciones();
        }
    }
}