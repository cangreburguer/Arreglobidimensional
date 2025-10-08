using System;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("==== MENÚ PRINCIPAL ====");
            Console.WriteLine("1. Promedio de Estudiantes y Asignaturas");
            Console.WriteLine("2. Almacenar y Procesar Información (Matriz)");
            Console.WriteLine("3. Cerrar");
            Console.Write("Selecciona una opción (1-3): ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    PromedioEstudiantesYAsignaturas();
                    break;
                case "2":
                    AlmacenarYProcesarInformacion();
                    break;
                case "3":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Opción no válida, intenta nuevamente.");
                    break;
            }
        }

        Console.WriteLine("¡Programa cerrado!");
    }

    static void PromedioEstudiantesYAsignaturas()
    {
        int[,] calificaciones = {
            {85, 90, 78},
            {88, 92, 80},
            {75, 80, 85},
            {90, 85, 88}
        };

        // Promedio de cada estudiante
        Console.Clear();
        Console.WriteLine("==== Promedio de Estudiantes y Asignaturas ====");
        for (int i = 0; i < 4; i++)
        {
            double promedioEstudiante = 0;
            for (int j = 0; j < 3; j++)
            {
                promedioEstudiante += calificaciones[i, j];
            }
            promedioEstudiante /= 3;
            Console.WriteLine($"Promedio del Estudiante {i + 1}: {promedioEstudiante}");
        }

        // Promedio de cada asignatura
        for (int j = 0; j < 3; j++)
        {
            double promedioAsignatura = 0;
            for (int i = 0; i < 4; i++)
            {
                promedioAsignatura += calificaciones[i, j];
            }
            promedioAsignatura /= 4;
            Console.WriteLine($"Promedio de la Asignatura {j + 1}: {promedioAsignatura}");
        }

        VolverAlMenu();
    }

    static void AlmacenarYProcesarInformacion()
    {
        Console.Clear();
        Console.WriteLine("==== Almacenar y Procesar Información :P ====");
        Console.Write("Ingresa el número de filas: ");
        int filas = int.Parse(Console.ReadLine());
        Console.Write("Ingresa el número de columnas: ");
        int columnas = int.Parse(Console.ReadLine());

        int[,] matriz = new int[filas, columnas];

        // En esta parte se puede ingresar los valores que queremos poner en la matriz
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"Ingresa el valor para la posición [{i},{j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        // Bueno, aquí se muestra la matriz
        Console.WriteLine("\nMatriz:");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }

        // Encontrar el valor máximo y mínimo
        int max = matriz[0, 0], min = matriz[0, 0];
        int filaMax = 0, colMax = 0, filaMin = 0, colMin = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[i, j] > max)
                {
                    max = matriz[i, j];
                    filaMax = i;
                    colMax = j;
                }
                if (matriz[i, j] < min)
                {
                    min = matriz[i, j];
                    filaMin = i;
                    colMin = j;
                }
            }
        }

        // Mostrar resultados de máximo y mínimo
        Console.WriteLine($"\nValor máximo: {max} en la posición [{filaMax},{colMax}]");
        Console.WriteLine($"Valor mínimo: {min} en la posición [{filaMin},{colMin}]");

        VolverAlMenu();
    }

    static void VolverAlMenu()
    {
        Console.WriteLine("\nPresiona cualquier tecla para volver al menú...");
        Console.ReadKey();
    }
}
