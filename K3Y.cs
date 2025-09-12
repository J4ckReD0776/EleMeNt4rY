using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana4_C_
{
    internal class K3Y
    {
        static void Main()
        {
            Console.WriteLine("Seleccione la figura para calcular el área:");
            Console.WriteLine("1: Cuadrado");
            Console.WriteLine("2: Rectángulo");
            Console.WriteLine("3: Triángulo");
            Console.WriteLine("4: Círculo");
            Console.Write("Opción: ");
            int opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el lado del cuadrado: ");
                    double lado = double.Parse(Console.ReadLine());
                    double areaCuadrado = lado * lado;
                    Console.WriteLine($"Área del cuadrado: {areaCuadrado}");
                    break;

                case 2:
                    Console.Write("Ingrese la base del rectángulo: ");
                    double baseRect = double.Parse(Console.ReadLine());
                    Console.Write("Ingrese la altura del rectángulo: ");
                    double alturaRect = double.Parse(Console.ReadLine());
                    double areaRectangulo = baseRect * alturaRect;
                    Console.WriteLine($"Área del rectángulo: {areaRectangulo}");
                    break;

                case 3:
                    Console.Write("Ingrese la base del triángulo: ");
                    double baseTri = double.Parse(Console.ReadLine());
                    Console.Write("Ingrese la altura del triángulo: ");
                    double alturaTri = double.Parse(Console.ReadLine());
                    double areaTriangulo = (baseTri * alturaTri) / 2;
                    Console.WriteLine($"Área del triángulo: {areaTriangulo}");
                    break;

                case 4:
                    Console.Write("Ingrese el radio del círculo: ");
                    double radio = double.Parse(Console.ReadLine());
                    double areaCirculo = Math.PI * radio * radio;
                    Console.WriteLine($"Área del círculo: {Math.Round(areaCirculo, 2)}");
                    break;

                default:
                    Console.WriteLine("Valor ingresado incorrecto");
                    break;
            }
        }
    }

}
