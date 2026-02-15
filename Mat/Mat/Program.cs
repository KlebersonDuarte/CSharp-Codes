using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1;
            double num2;
            double soma;
            double subtracao;
            double multiplicacao;
            double divisao;

            Console.WriteLine("Digite Dois numeros que eu irei fazer as operações matemáticas");
            Console.WriteLine("Primeiro número:");
            Console.SetCursorPosition(16,1);
            num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Segundo número:");
            Console.SetCursorPosition(16,2);
            num2 = Convert.ToDouble(Console.ReadLine());

            soma = num1 + num2;
            subtracao = num1 - num2;
            multiplicacao = num1 * num2;
            divisao = num1 / num2;

            Console.WriteLine("A soma é: " + soma);
            Console.WriteLine("A subtração é: " + subtracao);
            Console.WriteLine("A multiplicação é: " + multiplicacao);
            Console.WriteLine("A divisão é: " + divisao);
        }
    }
}
