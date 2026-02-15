using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    internal class Program
    {
        static void Linha()
        {
            for (int i = 0; i < 100; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine("");
        }

        static void Main(string[] args)
        {
                try
                {
                string[,] usuario = new string[10,2];
                string confirmar;
                Console.WriteLine("Bem-vindo à Biblioteca!");
                    Linha();
                    Console.WriteLine("Por favor escolha uma opção:");
                    Console.WriteLine("1 - Cadastrar-se");
                    Console.WriteLine("2 - Devolver Livro");
                    Console.WriteLine("3 - Pegar Livro");
                    Console.WriteLine("4 - Sair");

                    Console.SetCursorPosition(29, 2);
                    int escolha = int.Parse(Console.ReadLine());

                    switch (escolha)
                    {
                        case 1:
                            Console.Clear();
                            Console.WriteLine("Cadastro de usuário selecionado.");
                        Linha();
                        Console.Write("Digite seu email para o cadastro: ");
                        confirmar = Console.ReadLine();
                        foreach (var v in usuario)
                        {
                            if (confirmar == v)
                            {
                                for(int i = 0; i < 10; i++) { 
                                    if (usuario[i,0] == null)
                                    {
                                        usuario[i,0] = confirmar;
                                        Console.WriteLine("Cadastro realizado com sucesso!");
                                        break;

                                    }
                                }
                            }
                            else
                            {
                                Console.WriteLine("Email não cadastrado. Por favor, cadastre-se primeiro.");
                                return;
                            }
                        }
                        break;
                        case 2:
                        Console.Clear();
                        Console.WriteLine("Devolução de livro selecionada.");
                            // Lógica de devolução aqui
                            break;
                        case 3:
                        Console.Clear();
                        Console.WriteLine("Empréstimo de livro selecionado.");
                        Console.Write("Digite seu email para pegar o livro: ");
                        confirmar = Console.ReadLine();

                        foreach (var v in usuario)
                        {
                            if (confirmar == v)
                            {
                                Console.WriteLine("Faça escolha a categoria");
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Email não cadastrado. Por favor, cadastre-se primeiro.");
                                return;
                            }
                        }
                        break;
                        case 4:
                        Console.Clear();
                        Console.WriteLine("Saindo do sistema. Até logo!");
                            break;
                        default:
                        Console.Clear();
                        Console.WriteLine("Opção inválida. Tente novamente.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
        }
    }
