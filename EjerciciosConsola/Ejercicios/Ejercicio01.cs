using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosConsola.Ejercicios;
public static class Ejercicio01
{
    public static void Ejecutar()
    {
        Console.WriteLine("--- Ejercicio 1: saludo personalizado ---");
        Console.Write("Introduce tu nombre: ");
        string? nombre = Console.ReadLine();
        Console.WriteLine($"Hola, {nombre}. ¡Bienvenido al curso!");
    }
}
