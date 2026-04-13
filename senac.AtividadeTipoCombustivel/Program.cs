// ENTRADA
bool continuar = true;
double alcool = 4.83, gasolina = 6.15;
double litros = 0;
int tipo;

while (continuar)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("########################");
    Console.WriteLine("SISTEMA DE ABASTECIMENTO");
    Console.WriteLine("########################");
    Console.ResetColor();

    // Coleta de Dados
    Console.WriteLine("Qual o Tipo de Combustivel?");
    Console.WriteLine("1 - Gasolina");
    Console.WriteLine("2 - Alcool");
    Console.Write("\nOpcao: ");
    tipo = int.Parse(Console.ReadLine());

    // Tipo invalido
    if (tipo < 1 || tipo > 2)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Tipo invalido, tente novamente por favor!");
        Console.ResetColor();
        Thread.Sleep(1000);
        continue;
    }

    // PROCESSAMENTO - Definindo apenas a cor
    if (tipo == 1)
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
    }

    // DRY: Pergunta e leitura acontecem uma única vez para qualquer tipo
    Console.WriteLine("Quantos litros foram abastecidos?");
    litros = double.Parse(Console.ReadLine());

    // ENTREGA - Cálculo e exibição
    if (tipo == 1)
    {
        Console.WriteLine($"O valor total ficou em R${litros * gasolina}");
    }
    else
    {
        Console.WriteLine($"O Valor Total Ficou em R$ {litros * alcool}");
    }

    Console.ResetColor();
    Console.ReadKey();
}



