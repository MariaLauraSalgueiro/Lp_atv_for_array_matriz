//Crie um array para 5 nomes de alunos (digitados pelo usuário) e exiba todos usando for
//Maria Laura Salgueiro de Azevedo
public static class Atividade1Array
{
    public static void Executar()
    {
        string[] aluno = new string[5];
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Digite o nome do {i + 1}º aluno");
            aluno[i] = Console.ReadLine()!;


        }
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"O nome do {i + 1}º aluno é {aluno[i]}");
        }
    }
}