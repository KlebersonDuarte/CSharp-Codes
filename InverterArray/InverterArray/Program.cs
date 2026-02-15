using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InverterArray
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try {
                int[] armazem = new int[5];

                for (int i = 0; i < armazem.Length; i++) { 
                Console.Write("Digite um valor inteiro:");
                armazem[i] = int.Parse(Console.ReadLine());
                    Console.Clear();
                }

                Console.WriteLine("Lista atual:");
                for (int i = 0; i < armazem.Length; i++)
                {
                    Console.WriteLine(armazem[i]);
                }


                Console.WriteLine("Lista invertida:");
                for (int i = 4; i > -1; i--)
                {
                    Console.WriteLine(armazem[i]);
                }
            } 
            catch (Exception){ 
            
            }
        }
    }
}
