using ConsoleApp_2026_Primero_Curso_D;
using System;

Console.WriteLine("Hola curso");

Persona p = new Persona();

int numero = 30;
EvaluarMayorQueDiez(numero);

Console.Write("Ingrese un número: ");
if (int.TryParse(Console.ReadLine(), out int entrada))
{
    EvaluarMayorQueDiez(entrada);
}
else
{
    Console.WriteLine("Entrada inválida.");
}

static void EvaluarMayorQueDiez(int valor)
{
    if (valor > 10)
    {
        Console.WriteLine($"{valor} es mayor que 10.");
    }
    else
    {
        Console.WriteLine($"{valor} no es mayor que 10.");
    }
}
