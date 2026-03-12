using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace projeto.Exemplos;

public static class media
{
    public static void Executar()
    {

        Console.WriteLine("Primeira Prova: ");
        int n1 = int.Parse(Console.ReadLine());
        Console.WriteLine("Segunda Prova: ");
        int n2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Terceira Prova: ");
        int n3 = int.Parse(Console.ReadLine());
        Console.WriteLine("Quarta Prova: ");
        int n4 = int.Parse(Console.ReadLine());

        int media = (n1 + n2 + n3 + n4) / 4;
        Console.WriteLine("Sua média é "+ media);
    }
    
}