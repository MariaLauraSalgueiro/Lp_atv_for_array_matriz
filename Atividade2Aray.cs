//Crie um array para 6 números inteiros (digitados pelo usuário) e exiba todos usando for
//Maria Laura Salgueiro de Azevedo
public static class Atividade2Array
{
    public static void Executar()
    {
        string[] numero = new string[6];
        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine($"Digite o {i + 1}º numero");
            numero[i] = Console.ReadLine()!;

        }
        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine($"O {i + 1}º numero é : {numero[i]}");
        }

    }
}