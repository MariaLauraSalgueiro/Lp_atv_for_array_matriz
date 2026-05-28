//Crie um array para 5 números (digitado pelo usuário) e mostre qual é o maior valor digitado
//Maria Laura Salgueiro de Azevedo
using System.Diagnostics.Contracts;

public static class Atividade5Array
{
    public static void Executar()
    {
        double[] numero = new double[5];
        double maior = 0;
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"Digite o {i + 1}º numero");
            numero[i] = double.Parse(Console.ReadLine()!);
        }
        maior = 0;
        for (int verificar = 0; verificar < 5; verificar++)
        {
            if (maior < numero[verificar])
            {
                maior = numero[verificar];
            }
        }
        Console.WriteLine($"O maior número é {maior}");
    }
}