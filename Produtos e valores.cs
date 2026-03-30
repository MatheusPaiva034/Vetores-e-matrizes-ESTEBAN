//Matheus Paiva Batista 032064

string[] nomes = new string[10];
double[] precos = new double[10];
double valor;


for (int i = 0; i < 10; i++)
{
    Console.Write("Digite o nome do produto: ");
    nomes[i] = Console.ReadLine();

    Console.Write("Digite o preço do produto: ");
    precos[i] = double.Parse(Console.ReadLine());
}


Console.Write("\nDigite um valor para pesquisa: ");
valor = double.Parse(Console.ReadLine());

Console.WriteLine("\nProdutos com preço até " + valor + ":");


for (int i = 0; i < 10; i++)
{
    if (precos[i] <= valor)
    {
        Console.WriteLine("Produto: " + nomes[i] + " | Preço: " + precos[i]);
    }
}