using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nome;
            int pao;
            int bolo;
            double pp;
            double pb;

            Console.WriteLine("Digite o seu nome: ");
            Console.SetCursorPosition(19, 0);
            nome=Console.ReadLine();

            Console.WriteLine("Digite a quantidade de pães: ");
            Console.SetCursorPosition(33, 1);
            pao = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite a quantidade de bolos: ");
            Console.SetCursorPosition(33, 2);
            bolo = int.Parse(Console.ReadLine());

            pp = pao * 0.50;
            pb = bolo * 15;

            Console.WriteLine("Olá ",nome, " você comprou ",pao," pão(s) no total por apenas R$ ",pp,"e" ,bolo," bolo(s) por apenas R$", pb);
            Console.ReadLine();
        }
    }
}
