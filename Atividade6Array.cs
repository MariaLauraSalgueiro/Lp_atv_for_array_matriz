//Crie um array para 5 números (digitado pelo usuário) e ordene os números no array, na sequencia 
//apresente os números ordenados, utilizar somente recursos explicados em aula.
//Maria Laura Salgueiro de Azevedo
public static class Atividade6Array
{
    public static void Executar()
    {
        int[] ordenar = new int[5];
        for (int x = 0; x < 5; x++)
        {
            Console.WriteLine($"Digite o {x + 1}º número");
            ordenar[x] = int.Parse(Console.ReadLine()!);

        }
        for (int x = 0; x < 5; x++)
        {
            for (int y = x + 1; y < 5; y++)
            {
                if (ordenar[x] > ordenar[y])
                {
                    int aux = ordenar[x];
                    ordenar[x] = ordenar[y];
                    ordenar[y] = aux;
                }
            }
        }
        Console.WriteLine("Números ordenados");
        for (int x = 0; x < 5; x++)
        {
            Console.WriteLine($"{x + 1}º numero: {ordenar[x]}");
        }
    }

}