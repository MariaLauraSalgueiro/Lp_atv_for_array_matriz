//Crie uma matriz em que cada linha representa um aluno e cada coluna representa uma nota. Calcule a média de cada aluno
//Maria Laura Salgueiro de Azevedo
public static class Atividade5Matriz
{
    public static void Executar()
    {
        string[] nome = new string[3];

        for (int linha = 0; linha < 3; linha++)
        {
            Console.WriteLine($"Digite o {linha + 1} º nome");
            nome[linha] = Console.ReadLine()!;

        }


        int[,] numero = new int[3, 2];
        int soma = 0;
        int media = 0;
        int divisor = 0;

        for (int linha = 0; linha < 3; linha++)
        {
            for (int coluna = 0; coluna < 2; coluna++)
            {
                Console.WriteLine($"Digite a nota do aluno");
                numero[linha, coluna] = int.Parse(Console.ReadLine()!);
                soma += numero[linha, coluna];
                divisor++;

                if (coluna == 1)
                {
                    media = soma / divisor;
                    Console.WriteLine($" A media do aluno {nome[linha]} é {media}");
                    Console.WriteLine();
                }
            }

        }
    }
}