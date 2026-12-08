using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosConsola.Ejercicios
{
    public static class Ejercicio02
    {
        public static void Ejecutar()
        {
            Console.WriteLine("--- Ejercicio 2: Cálculo de área ---");
            Console.Write("Introduce la base del rectángulo: ");
            double baseRectangulo = double.Parse(Console.ReadLine());
            Console.Write("Introduce la altura del rectángulo: ");
            double alturaRectangulo = double.Parse(Console.ReadLine());
            double area = baseRectangulo * alturaRectangulo;
            Console.WriteLine($"El área del rectángulo es: {area}");
        }
    }
}