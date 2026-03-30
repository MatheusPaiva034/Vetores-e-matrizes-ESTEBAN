//Matheus Paiva Batista 032064

char[,] tabuleiro = new char[3, 3];
int jogadas = 0;
int linha, coluna;
char jogador;

for (int i = 0; i < 3; i++)
{
    for (int j = 0; j < 3; j++)
    {
        tabuleiro[i, j] = ' ';
    }
}

while (jogadas < 9)
{
    Console.Clear();

   
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine(" " + tabuleiro[i, 0] + " | " + tabuleiro[i, 1] + " | " + tabuleiro[i, 2]);
        if (i < 2) Console.WriteLine("---+---+---");
    }

    
    if (jogadas % 2 == 0)
        jogador = 'X';
    else
        jogador = 'O';

    Console.WriteLine("\nJogador " + jogador);

    Console.Write("Digite a linha (0 a 2): ");
    linha = int.Parse(Console.ReadLine());

    Console.Write("Digite a coluna (0 a 2): ");
    coluna = int.Parse(Console.ReadLine());

  
    if (tabuleiro[linha, coluna] == ' ')
    {
        tabuleiro[linha, coluna] = jogador;
        jogadas++;
    }
    else
    {
        Console.WriteLine("Posição ocupada! Pressione uma tecla...");
        Console.ReadKey();
        continue;
    }

    
    if (
        (tabuleiro[0, 0] == jogador && tabuleiro[0, 1] == jogador && tabuleiro[0, 2] == jogador) ||
        (tabuleiro[1, 0] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[1, 2] == jogador) ||
        (tabuleiro[2, 0] == jogador && tabuleiro[2, 1] == jogador && tabuleiro[2, 2] == jogador) ||
        (tabuleiro[0, 0] == jogador && tabuleiro[1, 0] == jogador && tabuleiro[2, 0] == jogador) ||
        (tabuleiro[0, 1] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 1] == jogador) ||
        (tabuleiro[0, 2] == jogador && tabuleiro[1, 2] == jogador && tabuleiro[2, 2] == jogador) ||
        (tabuleiro[0, 0] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 2] == jogador) ||
        (tabuleiro[0, 2] == jogador && tabuleiro[1, 1] == jogador && tabuleiro[2, 0] == jogador)
       )
    {
        Console.Clear();

       
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine(" " + tabuleiro[i, 0] + " | " + tabuleiro[i, 1] + " | " + tabuleiro[i, 2]);
            if (i < 2) Console.WriteLine("---+---+---");
        }

        Console.WriteLine("\nJogador " + jogador + " venceu!");
        return;
    }
}

Console.Clear();


for (int i = 0; i < 3; i++)
{
    Console.WriteLine(" " + tabuleiro[i, 0] + " | " + tabuleiro[i, 1] + " | " + tabuleiro[i, 2]);
    if (i < 2) Console.WriteLine("---+---+---");
}

Console.WriteLine("\nDeu velha (empate)!");