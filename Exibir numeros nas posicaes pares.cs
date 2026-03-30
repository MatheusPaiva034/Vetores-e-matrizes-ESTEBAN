//Matheus Paiva Batita 032064

int[] vetor = new int[15];

for (int i = 0; i < 15; i++)
{
    Console.Write("Digite um número para a posição " + i + ": ");
    vetor[i] = int.Parse(Console.ReadLine());
}

Console.WriteLine("\nNúmeros nas posições pares:");


for (int i = 0; i < 15; i++)
{
    if (i % 2 == 0) 
    {
        Console.WriteLine("Posição " + i + ": " + vetor[i]);
    }
}