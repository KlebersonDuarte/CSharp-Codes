using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multiplos3ou5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valor = 1000;
            int final = 0;

            for (int i = 0; i < valor; i++) {
                if (i % 3 == 0 || i % 5 ==0)
                {
                    final+= i;
                }
            }

            Console.WriteLine(final);
        }
    }
}
