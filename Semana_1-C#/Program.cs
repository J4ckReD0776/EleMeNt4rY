using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_1_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ejer1();
            Console.ReadKey(); //realizando detenimiento de consola
        }


        static void ejer1()
        {
            string nombre, carrera;

            Console.Write("ingrese su nombre");
            nombre = Console.ReadLine();

            Console.Write("ingrese su carrera");
            carrera = Console.ReadLine();

            Console.WriteLine($"/n{nombre}, bienvenido al curso FA de {carrera}");
        }
    }
}
