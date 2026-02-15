using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContarRepeticoes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                double[] numero = new double[5];
                double dig;
                int contador = 0;
                for (int i = 0; i < 5; i++)
                {
                    Console.Write("digite um numero:");
                    numero[i] = double.Parse(Console.ReadLine());
                }

                Console.Write("bora ver se repete?:");
                dig = double.Parse(Console.ReadLine());

                for (int i = 0; i < 5; i++) {
                    if (numero[i] == dig) {
                        contador++;
                    }
                    else
                    {
                        continue;
                    }
                
                }
                Console.WriteLine("O numero {0} aparece {1} veze(s)",dig,contador);
            }


            catch (Exception) { 
            Console.WriteLine("N foi");
            }
        }
    }
}
