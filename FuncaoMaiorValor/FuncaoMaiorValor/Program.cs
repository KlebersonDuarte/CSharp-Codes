using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuncaoMaiorValor
{
    internal class Program
    {

        static void MaiorValor(int[] valores)
        {
            int maior = valores[0];
            for (int i = 1; i < valores.Length; i++)
            {
                if (valores[i] > maior)
                {
                    maior = valores[i];
                }
            }
            Console.WriteLine("O maior valor é: " + maior);
        }
        static void Main(string[] args)
        {

            try 
            {
                int[] valores = new int[3];

                for (int i = 0; i < valores.Length; i++)
                {
                    Console.Write("Digite o valor " + (i + 1) + ":");
                    valores[i] = int.Parse(Console.ReadLine());
                }

                MaiorValor(valores);
            } 
            catch (Exception)
            {

            }
        }
    }
}
