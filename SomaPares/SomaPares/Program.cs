using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SomaPares
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int[,] numeros = new int[12,2];
                int soma = 0;

                for (int i = 0; i < 12; i++) {
                    Console.Write("Digite um numero inteiro:");
                    numeros[i,0] = int.Parse(Console.ReadLine());

                    if (numeros[i, 0] % 2 == 0)
                    {
                        numeros[i, 1] = numeros[i, 0];
                    }

                    else { 
                    numeros[i,1] = 0;
                    }
                    soma += numeros[i, 1];

                    Console.Clear();
                }

                for(int i=0; i< 12; i++)
                {

                    Console.WriteLine("Numeros par:{0}", numeros[i, 1]);
                }
                Console.WriteLine("Total par:" + soma);


            Console.ReadLine();
            }
            catch (Exception) {
                Console.WriteLine("error");
                Console.ReadLine();
            }
        }
    }
}
