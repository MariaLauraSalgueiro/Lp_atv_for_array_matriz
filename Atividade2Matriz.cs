//Crie uma matriz 2x3 com números inteiros (digitado pelo usuário)  e exiba todos em formato de tabela.
//Maria Laura Salgueiro de Azevedo
public static class Atividade2Matriz
{
    public static void Executar()
    {
        /*
        int[,] numero = new int[2, 3];

        Console.WriteLine($"Digite o primeiro numero");
        numero[0, 1] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Digite o segunddo numero");
        numero[0, 2] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Digite o terceiro numero");
        numero[1, 0] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Digite o quarto numero");
        numero[1, 1] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Digite o quinto numero");
        numero[1, 2] = int.Parse(Console.ReadLine()!);*/

        int[,] numero = new int[2, 3];
        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 3; coluna++)
            {
                Console.WriteLine($"Digite o numero da linha {linha} e coluna {coluna}");
                numero[linha, coluna] = int.Parse(Console.ReadLine()!);
            }
        }

        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 3; coluna++)
            {
                Console.WriteLine($"Linha{linha}, Coluna{coluna}:{numero[linha, coluna]}");

            }
        }

    }
}