using System;
namespace projeto.Exemplos;

public static class contagem
{
    public static void Executar()
    {


        Console.WriteLine(" contagem regressiva");

        Console.WriteLine("Numero da contagem: ");
        int numero = int.Parse(Console.ReadLine());

        while (numero >= 0)
        {
            Console.WriteLine(numero);
            numero--;
        }
    }
}