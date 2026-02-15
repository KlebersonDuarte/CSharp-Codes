using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContadorPersonalizado
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try 
            {
                double inicio = 0;
                double fim = 0;
                double inter = 0;

                Console.Write("Começo:");
                inicio = double.Parse(Console.ReadLine());

                Console.Write("Fim:");
                fim = double.Parse(Console.ReadLine());

                Console.Write("Intervalo:");
                inter = double.Parse(Console.ReadLine());

                if (fim < 0)
                {
                    for(double i = inicio;i>= fim; i -= inter)
                    {
                        Console.WriteLine(i);
                    }
                }

                else
                {
                    for (double i = inicio; i <= fim; i+=inter)
                    {
                        Console.WriteLine(i);
                    }
                }
            }
            catch (Exception)
            {

            }
        }
    }
}
