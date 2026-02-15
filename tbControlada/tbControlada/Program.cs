using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tbControlada
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Digite um numero:");
                double numero = Convert.ToDouble(Console.ReadLine());

                if (numero < 0)
                {
                    Console.WriteLine("Não aceitamos numeros negativos");
                }
                else if (numero > 0)
                {
                    for (int i = 1; i <= 10; i++)
                    {
                        double resultado = numero * i;
                        Console.WriteLine($"{numero} x {i} = {resultado}");
                    }
                }
                else
                {
                    Console.WriteLine("O resultado sempre será 0");
                }
            }
            catch (Exception ex) {
                Console.WriteLine("Ocorreu um erro: " + ex.Message);) 
            
           }
        }
    }
}
