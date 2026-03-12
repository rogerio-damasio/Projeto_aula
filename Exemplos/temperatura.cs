using System;
namespace projeto.Exemplos;

public static class temperatura
{
    public static void Executar()
    {

        Console.WriteLine("Tipo de converção: ");
        Console.WriteLine("1)Celsius para Fahrenheit");
        Console.WriteLine("2)Fahrenheit para Celsius");
        int x = int.Parse(Console.ReadLine());

        if (x == 1)
        {
            Console.WriteLine("Quantos Celsius: ");
            int gra = int.Parse(Console.ReadLine());
            int fal = (gra * 9 / 5) + 32;
            Console.WriteLine(fal + " Fahrenheit");
        }
        else if (x == 2)
        {
            Console.WriteLine("Quantos Fahrenheit: ");
            int fal = int.Parse(Console.ReadLine());
            int gra = (fal-32)*5/9;
            Console.WriteLine(gra + " Celsius");
        }
        else
        {
            Console.WriteLine("ERRO");
        }

    }
}