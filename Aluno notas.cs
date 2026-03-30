//Matheus Paiva Batista 032064

string[] nomes = new string[10];
double[,] notas = new double[10, 3];
double[] medias = new double[10];


for (int i = 0; i < 10; i++)
{
    Console.Write("\nDigite o nome do aluno: ");
    nomes[i] = Console.ReadLine();

    double soma = 0;

    for (int j = 0; j < 3; j++)
    {
        Console.Write("Digite a nota " + (j + 1) + ": ");
        notas[i, j] = double.Parse(Console.ReadLine());
        soma += notas[i, j];
    }

    medias[i] = soma / 3;
}

Console.WriteLine("\n===== RELATÓRIO =====");


for (int i = 0; i < 10; i++)
{
    if (medias[i] >= 7)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Red;
    }

    Console.WriteLine("\nAluno: " + nomes[i]);
    Console.WriteLine("Notas: " + notas[i, 0] + ", " + notas[i, 1] + ", " + notas[i, 2]);
    Console.WriteLine("Média: " + medias[i]);

    if (medias[i] >= 7)
    {
        Console.WriteLine("Situação: Aprovado");
    }
    else
    {
        Console.WriteLine("Situação: Reprovado");
    }
}


Console.ResetColor();