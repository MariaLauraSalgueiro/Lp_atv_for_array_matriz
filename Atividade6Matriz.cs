//Crie uma matriz 2x3 com números inteiros e mostre qual é o maior valor da matriz
//Maria Laura Salgueiro de Azevedo
public static class Atividade6Matriz
{
    public static void Executar()
    {
        int[,] valor = new int[2, 3];
        double maior = 0;

        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 3; coluna++)
            {
                Console.WriteLine($"Digite o {linha + 1} º numero");
                valor[linha, coluna] = int.Parse(Console.ReadLine()!);

            }

        }

        maior = valor[0, 0];
        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 3; coluna++)
            {
                if (maior < valor[linha, coluna])
                {
                    maior = valor[linha, coluna];

                }
            }
        }

        Console.WriteLine($" O maior numero é {maior}");

    }
}