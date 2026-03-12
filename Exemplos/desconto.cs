using System;
namespace projeto.Exemplos;

public static class desconto
{
    public static void Executar()
    {
        Console.WriteLine("Preço do Produto: ");
        int pre = int.Parse(Console.ReadLine());
        Console.WriteLine("Desconto do Produto: ");
        int des = int.Parse(Console.ReadLine());

        int val = (pre * des) / 100;
        int final = pre - val;
        Console.WriteLine("O valor final do produto é R$"+final);
    }
}
