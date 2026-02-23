using System;

Console.WriteLine("Controle de Animais - Cadastro");

int quantidade = 0;
while (true)
{
	Console.Write("Quantos animais deseja cadastrar? ");
	var line = Console.ReadLine();
	if (int.TryParse(line, out quantidade) && quantidade > 0)
		break;
	Console.WriteLine("Por favor informe um número inteiro maior que zero.");
}

Animal[] animais = new Animal[quantidade];

for (int i = 0; i < quantidade; i++)
{
	Console.WriteLine($"\nAnimal #{i + 1}");
	Console.Write("Nome: ");
	string nome = Console.ReadLine() ?? string.Empty;
	Console.Write("Tipo (Cachorro - 0 /Gato - 1/Peixe - 2): ");
	int tipo = int.Parse(Console.ReadLine());
	if (tipo < 0 || tipo > 2)
	{
		Console.WriteLine("Tipo inválido. O tipo do animal será definido como Peixe.");
		tipo = 2; // Define como Peixe
	}
	var a = new Animal();
	a.Nome = nome;
	a.Tipo = (TipoAnimal)tipo;
	animais[i] = a;
}

int cachorros = 0, gatos = 0, peixes = 0;
foreach (var a in animais)
{
	var t = a.Tipo;
	if (t == TipoAnimal.Cachorro) cachorros++;
	else if (t == TipoAnimal.Gato) gatos++;
	else peixes++;
}

Console.WriteLine("\nResumo dos animais cadastrados:");
Console.WriteLine($"Cachorros: {cachorros}");
Console.WriteLine($"Gatos: {gatos}");
Console.WriteLine($"Peixes: {peixes}");

