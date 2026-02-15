using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Idosos
{
    internal class Program
    {
        public static void Linha()
        {
            for (int i = 0; i < 80; i++) {
                Console.Write("=");
            }
            Console.WriteLine("");
        }
        static void Main(string[] args)
        {
            try
            {
                string[,] pessoas = new string[5, 3];
                string nome;
                string classe;
                int idade = 0;
                int contador = 0;
                double media = 0;
                int soma = 0;

                while (true)
                {
                    for (int i = 0; i < 5; i++)
                    {
                        Linha();
                        Console.Write("Digite o nome da pessoa: ");
                        nome = Console.ReadLine();
                        pessoas[i, 0] = nome;
                        Linha();
                        Console.Write("Digite a idade da pessoa: ");
                        idade = int.Parse(Console.ReadLine());
                        pessoas[i, 1] = idade.ToString();
                        Linha();


                        if (idade >60)
                        {
                            classe = "Idoso";
                            pessoas[i, 2] = classe;
                            contador ++;
                            soma += idade;
                           
                            media = soma/contador;
                        }

                        else
                        {
                            classe = "Vai viver mais";
                            pessoas[i, 2] = classe;
                        }


                            Console.Clear();
                    }


                    for (int i = 0; i < 5; i++)
                    {
                        Console.WriteLine("Pessoa {0}: Nome = {1}, Idade = {2}, Faixa = {3}",
                            i + 1, pessoas[i, 0], pessoas[i, 1], pessoas[i,2]);
                    }
                    Linha();
                    Console.WriteLine("Média dos idosos:" + media);
                    Linha();

                    Console.WriteLine("\nAperte ENTER para repetir...");
                    Linha();
                    Console.ReadLine();
                    Console.Clear();
                }


            }
            catch (Exception) { 
            
            }
        }
    }
}
