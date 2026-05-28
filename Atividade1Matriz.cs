//Crie uma matriz 2x2 de nomes (digitado pelo usuário) e exiba todos os nomes usando for aninhado. 
//Maria Laura Salgueiro de Azevedo
using System.ComponentModel.DataAnnotations.Schema;

public static class Atividade1Matriz
{
    public static void Executar()
    {
        /*
        string[,] nome = new string[2, 2];

        Console.WriteLine($"Digite o primeiro nome");
        nome[0, 0] = Console.ReadLine()!;

        Console.WriteLine($"Digite o segundo nome");
        nome[0, 1] = Console.ReadLine()!;

        Console.WriteLine($"Digite o terceiro nome");
        nome[1, 0] = Console.ReadLine()!;

        Console.WriteLine($"Digite o quarto nome");
        nome[1, 1] = Console.ReadLine()!;*/

        string[,] nome = new string[2, 2];
        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 2; coluna++)
            {
                Console.WriteLine($"Digite o nome da linha {linha} e coluna {coluna}");
                nome[linha, coluna] = Console.ReadLine()!;
            }
        }

        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; linha < 2; linha++)
            {
                Console.WriteLine($"Linha{linha}, Coluna{coluna}:{nome[linha, coluna]}");
            }
        }
    }
}