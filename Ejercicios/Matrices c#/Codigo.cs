using System;

class Program
{
    static void Main()
    {
        double[,] notas = new double[5, 3];
        double[] promedios = new double[5];

        // Ingresar las calificaciones
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine("\nEstudiante " + (i + 1));

            for (int j = 0; j < 3; j++)
            {
                double nota;

                do
                {
                    Console.Write("Ingrese la nota del corte " + (j + 1) + ": ");

                    bool valido = double.TryParse(
                        Console.ReadLine(), out nota);

                    if (!valido || nota < 0 || nota > 5)
                    {
                        Console.WriteLine("Error: ingrese una nota entre 0 y 5.");
                        nota = -1;
                    }

                } while (nota < 0 || nota > 5);

                notas[i, j] = nota;
            }
        }

        // Mostrar la matriz de calificaciones
        Console.WriteLine("\n===== MATRIZ DE CALIFICACIONES =====");
        Console.WriteLine("Estudiante\tCorte 1\tCorte 2\tCorte 3\tPromedio");

        double mayorPromedio = -1;
        int mejorEstudiante = 0;

        for (int i = 0; i < 5; i++)
        {
            double suma = 0;

            for (int j = 0; j < 3; j++)
            {
                suma += notas[i, j];
            }

            // Calcular promedio
            promedios[i] = suma / 3;

            // Buscar el promedio más alto
            if (promedios[i] > mayorPromedio)
            {
                mayorPromedio = promedios[i];
                mejorEstudiante = i;
            }

            // Mostrar resultados
            Console.Write("Estudiante " + (i + 1) + "\t");

            for (int j = 0; j < 3; j++)
            {
                Console.Write(notas[i, j].ToString("F2") + "\t");
            }

            Console.WriteLine(promedios[i].ToString("F2"));
        }

        // Mostrar si aprueba o reprueba
        Console.WriteLine("\n===== RESULTADOS =====");

        for (int i = 0; i < 5; i++)
        {
            Console.Write("Estudiante " + (i + 1) +
                " - Promedio: " + promedios[i].ToString("F2"));

            if (promedios[i] >= 3.0)
            {
                Console.WriteLine(" - APROBADO");
            }
            else
            {
                Console.WriteLine(" - REPROBADO");
            }
        }

        // Estudiante con mayor promedio
        Console.WriteLine("\n===== MEJOR ESTUDIANTE =====");
        Console.WriteLine("El estudiante con mayor promedio es: " +
            (mejorEstudiante + 1));

        Console.WriteLine("Su promedio es: " +
            mayorPromedio.ToString("F2"));

        Console.ReadKey();
    }
}
