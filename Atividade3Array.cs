//Crie um array para 5 números inteiros (digitados pelo usuário) e calcule a soma de todos os valores
//Maria Laura Salgueiro de Azevedo
using System.Runtime.Versioning;

public static class Atividade3Array
{
    public static void Executar()
    {
        int[] numero = new int[5];
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Digite a {i + 1}º numero");
            numero[i] = int.Parse(Console.ReadLine()!);
        }
        int soma = 0;
        for (int i = 0; i < 5; i++)
        {
            soma = soma + numero[i];

        }
        Console.WriteLine($"A soma é {soma}");


    }
}