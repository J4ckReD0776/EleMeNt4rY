using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana4_C_
{
    internal class G0ld
    {
      
        static void Main()
        {
            Console.Write("Ingrese su edad: ");
            string entrada = Console.ReadLine();
            int edad;

            // Validar que la entrada sea un número entero válido
            if (int.TryParse(entrada, out edad))
            {
                if (edad < 18)
                {
                    Console.WriteLine("Menor de edad");
                }
                else if (edad >= 18 && edad <= 64)
                {
                    Console.WriteLine("Adulto");
                }
                else if (edad >= 65)
                {
                    Console.WriteLine("Adulto mayor");
                }
                else
                {
                    Console.WriteLine("Edad no válida");
                }
            }
            else
            {
                Console.WriteLine("Por favor, ingrese un número válido para la edad.");
            }
        }
    }

}
