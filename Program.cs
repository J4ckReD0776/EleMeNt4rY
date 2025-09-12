using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese un número decimal: ");
            double num = double.Parse(Console.ReadLine());

            double raiz2 = Math.Sqrt(num);
            int redo = (int)Math.Round(num, 0);
            double cubo = Math.Pow(num, 3);
            double raiz3 = Math.Pow(num, 1 / 3);

            Console.WriteLine("raiz2: " + raiz2);
            Console.WriteLine("redondo: " + redo);
            Console.WriteLine("Al cubo: " + cubo);
            Console.WriteLine("raiz3: " + raiz3);
        }

        static void ejer5()
        {
            Console.WriteLine("Ingrese un numero: ");
            string num = Console.ReadLine();

            int entero = int.Parse(num);
            double deci = double.Parse(num);

            Console.WriteLine("resto: " + entero % 2);
            Console.WriteLine("divi 3: " + deci / 3);
        }

       
        static void ejer6()
        {
            Console.Write("Ingrese la cantidad de segundos: ");
            int totalSegundos = int.Parse(Console.ReadLine());

            int horas = totalSegundos / 3600;
            int minutos = (totalSegundos % 3600) / 60;
            int segundosRestantes = totalSegundos % 60;

            Console.WriteLine($"Horas: {horas}");
            Console.WriteLine($"Minutos: {minutos}");
            Console.WriteLine($"Segundos restantes: {segundosRestantes}");
        }
    }


}

