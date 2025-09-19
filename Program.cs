using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operadores_Matematicos_Avancados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // potenciação

            double potenciacao = Math.Pow(4, 2);
            Console.WriteLine(potenciacao);
            

            // radiciação
            double raiz = 4;
            double radiaciacao = Math.Pow(81, 1 /raiz);
            Console.WriteLine(radiaciacao);
            

            double base10 = Math.Log10(100);
            Console.WriteLine(base10);
            Console.ReadKey();

        }
    }
}
