namespace AlgoritmosBidimensionales
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                MostrarMenuPrincipal();

                Console.Write("\nSeleccione una opción (1-3): ");
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        EjecutarPromedioEstudiantes();
                        break;

                    case "2":
                        EjecutarProcesamientoMatrices();
                        break;

                    case "3":
                        continuar = false;
                        Console.WriteLine("\n¡Gracias por usar la aplicación!");
                        Console.WriteLine("Presione cualquier tecla para salir...");
                        Console.ReadKey();
                        break;

                    default:
                        Console.WriteLine("\n❌ Opción no válida. Intente nuevamente.");
                        Console.WriteLine("Presione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("          APLICACIÓN DE PROCESAMIENTO DE MATRICES         ");
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine();
            Console.WriteLine(" MENÚ PRINCIPAL:");
            Console.WriteLine(" ────────────────────────────────────────────────────────");
            Console.WriteLine("  1. 📊 Promedio de Estudiantes");
            Console.WriteLine("  2. 🔍 Procesamiento de Matrices Personalizadas");
            Console.WriteLine("  3. 🚪 Salir");
            Console.WriteLine();
            Console.WriteLine("══════════════════════════════════════════════════════════");
        }

        static void EjecutarPromedioEstudiantes()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("               PROMEDIO DE ESTUDIANTES                   ");
            Console.WriteLine("══════════════════════════════════════════════════════════");

            try
            {
                var promedioEstudiantes = new PromedioEstudiantes();
                promedioEstudiantes.Ejecutar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n══════════════════════════════════════════════════════════");
            Console.WriteLine("Presione cualquier tecla para volver al menú principal...");
            Console.ReadKey();
        }

        static void EjecutarProcesamientoMatrices()
        {
            Console.Clear();
            Console.WriteLine("══════════════════════════════════════════════════════════");
            Console.WriteLine("        PROCESAMIENTO DE MATRICES PERSONALIZADAS         ");
            Console.WriteLine("══════════════════════════════════════════════════════════");

            try
            {
                var procesamientoMatrices = new ProcesamientoMatrices();
                procesamientoMatrices.Ejecutar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Error: {ex.Message}");
            }

            Console.WriteLine("\n══════════════════════════════════════════════════════════");
            Console.WriteLine("Presione cualquier tecla para volver al menú principal...");
            Console.ReadKey();
        }
    }
}