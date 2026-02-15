using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaiorMenor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try { 

            double maior = 0,menor = 0,numero;


            for (int i = 0; i < 15; i++) {
                Console.Write("Digite um numero:");
                numero = double.Parse(Console.ReadLine());


                    if (i == 0)
                    {
                        // no primeiro número, define maior e menor iguais ao primeiro valor
                        maior = numero;
                        menor = numero;
                    }
                    else
                    {
                        if (numero > maior) maior = numero;
                        if (numero < menor) menor = numero;
                    }
                }
                

                Console.WriteLine("Maior:{0},Menor:{1}", maior, menor);
                Console.ReadLine();
            }
            catch (Exception)
            {
                Console.WriteLine("error");
                Console.ReadLine();
            }
        }
    }
}
