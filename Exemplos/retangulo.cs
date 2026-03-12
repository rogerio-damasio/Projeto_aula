using System;
using System;
namespace projeto.Exemplos;

public static class retangulo
{
    public static void Executar()
    {


            Console.WriteLine("Retângulo");

            Console.WriteLine("Número da altura:");
            int al = int.Parse(Console.ReadLine());
            Console.WriteLine("Número da largura:");
            int lar = int.Parse(Console.ReadLine());

            int reta = lar * al;
            Console.WriteLine("Seu retângulo tem "+reta+" de área");

        
     }
}