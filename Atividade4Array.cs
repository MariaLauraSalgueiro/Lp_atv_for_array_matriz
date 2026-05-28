//Crie um array para 4 notas  (digitado pelo usuario) e calcule a média final
//Maria Laura Salgueiro de Azevedo

using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;

public static class Atividade4Array
{
    public static void executar()
    {
        double[] notas = new double[4];
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Digite a {i + 1}º nota");
            notas[i] = double.Parse(Console.ReadLine()!);
        }
        double media = 0;
        for (int i = 0; i < 4; i++)
        {
            media += notas[i];

        }
        Console.WriteLine($"A média final é {media / 4}");
    }
}