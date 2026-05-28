//Crie uma matriz 2x2 com números inteiros e calcule a soma de todos os valores.
//Maria Laura Salgueiro de Azevedo
public static class Atividade3MAtriz
{
    public static void Executar()
    {
        /*
        int[,] numeros = new int[2, 2];
        int soma = 0;

        Console.WriteLine($"Digite o primeiro numero");
        numeros[0, 1] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Didite o segundo numero");
        numeros[0, 1] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Digite o terceiro numero");
        numeros[1, 0] = int.Parse(Console.ReadLine()!);

        Console.WriteLine($"Digite o quarto numero");
        numeros[1, 1] = int.Parse(Console.ReadLine()!); */
        int[,] numeros = new int[2, 2];
        int soma = 0;
        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 2; coluna++)
            {
                Console.WriteLine($"Digite o numero da linha {linha} e coluna {coluna}");
                numeros[linha, coluna] = int.Parse(Console.ReadLine()!);
            }
        }

        for (int linha = 0; linha < 2; linha++)
        {
            for (int coluna = 0; coluna < 2; coluna++)
            {
                soma = soma + numeros[linha, coluna];
            }
        }

        Console.WriteLine($"A soma dos numeros é {soma}");








    }
}