using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string game;
            int num;
            int total;

            Console.WriteLine("Digite quantos jogos você comprou: ");
            Console.SetCursorPosition(36, 0);
            num = int.Parse(Console.ReadLine());

            Console.WriteLine("você comprou" + num + "jogo,você gostou do que compraste?");
            Console.SetCursorPosition(40, 1);
            Console.ReadLine();
        }
    }
}
