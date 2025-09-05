using System;

class Program
{
    static void Main()
    {
        // Ejercicio 1
        Console.Write("Por favor, ingresa tu nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Por favor, ingresa tu carrera: ");
        string carrera = Console.ReadLine();

        Console.WriteLine($"{nombre}, Bienvenido al curso de Fundamentos de Algoritmos de la carrera {carrera}");

        // Ejercicio 2
        // Imprimir el nombre entre comillas dobles
        Console.WriteLine($"\"{nombre}\"");

        // Ejercicio 3
        Console.Write("Ingresa el primer número entero: ");
        int num1 = int.Parse(Console.ReadLine());

        Console.Write("Ingresa el segundo número entero: ");
        int num2 = int.Parse(Console.ReadLine());

        int suma = num1 + num2;
        int resta = num1 - num2;
        int multiplicacion = num1 * num2;

        Console.WriteLine($"Suma: {suma}");
        Console.WriteLine($"Resta: {resta}");
        Console.WriteLine($"Multiplicación: {multiplicacion}");

        // Para la división, verificamos que el divisor no sea cero
        if (num2 != 0)
        {
            double division = (double)num1 / num2;
            Console.WriteLine($"División: {division}");
        }
        else
        {
            Console.WriteLine("No se puede dividir entre cero.");
        }
    }
}