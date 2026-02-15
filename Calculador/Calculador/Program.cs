using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculador
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int opcao = 0;
            while (opcao != 5)
            {
                try
                {

                    Console.Clear();
                    Console.WriteLine("Escolha uma opção:");

                    Console.WriteLine("1- Somar");
                    Console.WriteLine("2- Subtrair");
                    Console.WriteLine("3- Multiplicar");
                    Console.WriteLine("4- Dividir");
                    Console.WriteLine("5- Sair");
                    Console.SetCursorPosition(19, 0);
                    opcao = int.Parse(Console.ReadLine());

                    switch (opcao)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Você escolheu somar.");

                            Console.Write("Digite o primeiro número:");
                            double num1 = double.Parse(Console.ReadLine());
                            Console.Write("Digite o segundo número:");
                            double num2 = double.Parse(Console.ReadLine());
                            double resultado = num1 + num2;
                            Console.Write($"O resultado da soma é: {resultado}");
                            Console.ReadLine();
                            break;
                        case 2:
                            Console.Clear();
                            Console.WriteLine("Você escolheu subtrair.");
                            Console.Write("Digite o primeiro número:");
                            num1 = double.Parse(Console.ReadLine());
                            Console.Write("Digite o segundo número:");
                            num2 = double.Parse(Console.ReadLine());
                            resultado = num1 - num2;
                            Console.WriteLine($"O resultado da subtração é: {resultado}");
                            Console.ReadLine();
                            break;
                        case 3:
                            Console.Clear();
                            Console.WriteLine("Você escolheu multiplicar.");

                            Console.Write("Digite o primeiro número:");
                            num1 = double.Parse(Console.ReadLine());
                            Console.Write("Digite o segundo número:");
                            num2 = double.Parse(Console.ReadLine());
                            resultado = num1 * num2;
                            Console.Write($"O resultado da multiplicação é: {resultado}");
                            Console.ReadLine();
                            break;
                        case 4:
                            Console.Clear();
                            Console.WriteLine("Você escolheu dividir.");
                            Console.Write("Digite o primeiro número:");
                            num1 = double.Parse(Console.ReadLine());
                            Console.Write("Digite o segundo número:");
                            num2 = double.Parse(Console.ReadLine());
                            if (num2 != 0)
                            {
                                resultado = num1 / num2;
                                Console.Write($"O resultado da divisão é: {resultado}");
                            }
                            else
                            {
                                Console.Write("Erro: Divisão por zero não é permitida.");
                            }
                            Console.ReadLine();
                            break;
                        case 5:
                            Console.Clear();
                            Console.Write("Saindo...");
                            break;
                        default:
                            Console.Clear();
                            Console.Write("Opção inválida. Tente novamente.");
                            Console.ReadLine();
                            break;
                    }



                }
                catch (Exception)
                {
                    Console.Clear();
                    Console.Write("Erro: Entrada inválida. Certifique-se de digitar números válidos.");
                    Console.ReadLine();
                }

            }
        }
    }
}
