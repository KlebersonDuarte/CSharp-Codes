using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chuva
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double chove;
            double temperatura;
            double chuva;
            double blusa;

            Console.WriteLine("Digite a temperatura: ");
            Console.SetCursorPosition(21, 0);
            temperatura = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Digite a porcentagem de chuva: ");
            Console.SetCursorPosition( 30, 1);
            chove = Convert.ToDouble(Console.ReadLine());

            chuva = chove;
            blusa = temperatura;

            if (chove > 75 && temperatura < 20)
            {
                Console.WriteLine("Vai chover, leve uma blusa!");
            }

            if (chove > 75 && temperatura >= 20)
            {
                Console.WriteLine("Vai chover, mas não precisa levar uma blusa.");
            }

            if (chove <= 75 && temperatura < 20)
            {
                Console.WriteLine("Não vai chover, mas leve uma blusa.");
            }
            else
            {
                Console.WriteLine("Não vai chover e não precisa levar uma blusa.");
            }


        }
    }
}
