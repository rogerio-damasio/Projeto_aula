using projeto.Exemplos;
using System;
namespace Projeto;

class Program
{

    public static void Main(string[] args)
    {
        Console.WriteLine("1)retangulo ");
        Console.WriteLine("2)contagem");
        Console.WriteLine("3)temperatura");
        Console.WriteLine("4)media");
        Console.WriteLine("5)desconto");
        Console.WriteLine("Digite atividade ");

        int x = int.Parse(Console.ReadLine());

        if (x == 1)
        {
            retangulo.Executar();
        }else if (x==2)
        {
            contagem.Executar();
        }
        else if (x == 3)
        {
            temperatura.Executar();
        }
        else if (x == 4)
        {
            media.Executar();
        }
        else if (x == 5)
        {
            desconto.Executar();
        }
        else
        {
            Console.WriteLine("ERRO");
        }
    }
}