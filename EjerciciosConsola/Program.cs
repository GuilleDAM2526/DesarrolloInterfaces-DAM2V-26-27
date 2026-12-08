using EjerciciosConsola.Ejercicios;

var ejercicios = new Dictionary<int, (string Descripcion, Action Accion)>
{
    [1] = ("Tema 1 - Saludo personalizado", Ejercicio01.Ejecutar),
    [2] = ("Tema 1 - Cálculo de área", Ejercicio02.Ejecutar)
    // Añade aquí nuevos ejercicios siguiendo el mismo formato
};

int opcion;
do
{
    Console.Clear();
    Console.WriteLine("==========================================");
    Console.WriteLine("   SELECTOR DE EJERCICIOS DE CONSOLA");
    Console.WriteLine("==========================================");

    foreach (var item in ejercicios)
    {
        Console.WriteLine($"  {item.Key}. {item.Value.Descripcion}");
    }
    Console.WriteLine("  0. Salir");
    Console.Write("Elige una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        opcion = -1;
    }

    if (ejercicios.TryGetValue(opcion, out var ejercicioSeleccionado))
    {
        Console.Clear();
        ejercicioSeleccionado.Accion.Invoke();
        Console.WriteLine("Pulsa cualquier tecla para volver al menú...");
        Console.ReadKey(true);
    }
    else if (opcion != 0)
    {
        Console.WriteLine("Opción no válida. Pulsa una tecla para reintentar...");
        Console.ReadKey(true);
    }

} while (opcion != 0);