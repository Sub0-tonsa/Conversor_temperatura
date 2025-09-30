using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace converter_temperatura
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1 - passo = variaveis
            float TempeC, TempeF;

            // 2 - passo = valores de entrada
            Console.WriteLine("Coversor de Temperatura");

            Console.Write("Entre com uma temperatura em C°: ");
            TempeC =  float.Parse(Console.ReadLine());

            // 3 - passo = processamento

            TempeF = (9 * TempeC + 160) / 5;

            // 4 - passo = Saida

            Console.WriteLine($"A temperatura Fahrenheit é: {TempeF} ");

        
            Console.WriteLine("Digite a tecla (enter)");
            Console.ReadKey();
        }
    }
}
