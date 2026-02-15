using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Compra_Treino
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double Total;
            double Pago;

            Console.Clear();
            Console.WriteLine("Digite o valor total da compra: ");
            Console.SetCursorPosition(31, 0);  
            Total = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Digite o valor pago: ");
            Console.SetCursorPosition(20, 1);
            Pago = Convert.ToDouble(Console.ReadLine());

            if (Pago < Total)
            {
                Console.WriteLine("Valor insuficiente, tente novamente.");
            }
            else
            {
                double troco = Pago - Total;
                Console.WriteLine("O troco é de R$ "+troco);
            }
        }
    }
}
