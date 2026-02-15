using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prod
{
    internal class Program
    {
        string long produtos(vendaprodutos)
        {
            string vendaprodutos = "";
        }

        static void Main(string[] args)
        {
while (true)
            {


                Console.WriteLine("Oque você deseja?");
                Console.WriteLine("1 - Vender"); 
                Console.WriteLine("2 - Comprar");
                Console.WriteLine("3 - Carrinho");
                Console.WriteLine("4 - Sair");
                Console.Write("");
                try { 
                int escolha = int.Parse(Console.ReadLine());
                switch(escolha)
                {
                    case 1:
                        Console.WriteLine("Você escolheu vender");
                        Console.Write("Digite o nome do produto que deseja vender: ");
                        string produtos= Console.ReadLine();

                        break;
                    case 2:
                        Console.WriteLine("Você escolheu comprar");
                        Console.Write("Escolha o produto que deseja comprar: " +produtos.get);
                        break;

                    case 3:
                        Console.WriteLine("Você escolheu ver o carrinho");
                        break;
                    case 4:
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
                }
                catch
                {
                    Console.WriteLine("Opção inválida");
                }
            }



        }
    }
}
