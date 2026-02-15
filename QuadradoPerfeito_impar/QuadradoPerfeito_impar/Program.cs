using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace QuadradoPerfeito_impar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //long = número inteiro gigante.
            // Maior que int.
            //Serve pra contas enormes

            long k = 315000; // quantidade de ímpares até 631000
                             // Fórmula da soma dos quadrados dos ímpares
            long soma = k * (2 * k - 1) * (2 * k + 1) / 3;

            Console.WriteLine("Soma dos quadrados ímpares = " + soma);

            Console.ReadLine();

        }
    }
}
