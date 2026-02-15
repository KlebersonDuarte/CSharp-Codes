using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FiltroNomes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try {
                string[] nomes = new string[5];
                for(int i = 0; i < nomes.Length; i++)
                {
                    Console.Write("Digite um nome:");
                    nomes[i] = Console.ReadLine();
                    Console.Clear();
                }

                foreach (string nome in nomes)
                {
                    if (nome.Length == 5)
                    {
                        Console.WriteLine(nome);
                    }

                    else continue;
                }

                for (int i = 0; i < nomes.Length; i++)
                {
                    if (nomes[i].Length == 5)
                    {
                        Console.WriteLine(nomes[i]);
                    }
                    else continue;
                }
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ocorreu um erro: " + ex.Message);
            }
        }
    }
}
