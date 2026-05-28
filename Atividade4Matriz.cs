//Crie uma matriz 3x2 de notas e calcule a média geral de todas as notas. 
//Encontre uma forma que o divisor (do cálculo da média) seja uma variável incrementada (não atribuir um valor fixo)
//Maria Laura Salgueiro de Azevedo
public static class Atividade4Matriz
{
    public static void Executar()
    {
        int[,] numero = new int[3, 2];
        int soma = 0;
        int media = 0;
        int divisor = 0;

        for (int coluna = 0; coluna < 2; coluna++)
        {
            for (int linha = 0; linha < 3; linha++)
            {
                Console.WriteLine($"Digite o seu numero");
                numero[linha, coluna] = int.Parse(Console.ReadLine()!);
                soma += numero[linha, coluna];
                divisor++;
            }
        }


        for (int linha = 0; linha < 3; linha++)
        {
            for (int coluna = 0; coluna < 2; coluna++)
            {
                soma = soma + numero[linha, coluna];
                media = soma / 6;

            }
        }
        media = soma / divisor;
        Console.WriteLine($"A media dos numeros {media}");
    }

}