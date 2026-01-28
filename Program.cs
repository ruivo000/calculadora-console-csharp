using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("==== CALCULADORA EM C# ====\n");

        double n1;
        double n2;
        int opcao;
        bool valido;

        do
        {
            Console.WriteLine("Digite o primeiro número:");
            valido = double.TryParse(Console.ReadLine(), out n1);

            if (!valido)
            {
                Console.WriteLine("Entrada inválida! Digite apenas números.\n");
            }

        } while (!valido);

        
        do
        {
            Console.WriteLine("Digite o segundo número:");
            valido = double.TryParse(Console.ReadLine(), out n2);

            if (!valido)
            {
                Console.WriteLine("Entrada inválida! Digite apenas números.\n");
            }

        } while (!valido);

        
        do
        {
            Console.WriteLine("\nEscolha a operação:");
            Console.WriteLine("1 - Somar");
            Console.WriteLine("2 - Subtrair");
            Console.WriteLine("3 - Multiplicar");
            Console.WriteLine("4 - Dividir");

            valido = int.TryParse(Console.ReadLine(), out opcao);

            if (!valido || opcao < 1 || opcao > 4)
            {
                Console.WriteLine("Opção inválida! Escolha um número de 1 a 4.\n");
                valido = false;
            }

        } while (!valido);

        
        Console.WriteLine();

        switch (opcao)
        {
            case 1:
                Console.WriteLine($"Resultado: {n1 + n2}");
                break;

            case 2:
                Console.WriteLine($"Resultado: {n1 - n2}");
                break;

            case 3:
                Console.WriteLine($"Resultado: {n1 * n2}");
                break;

            case 4:
                if (n2 == 0)
                {
                    Console.WriteLine("Erro: divisão por zero não é permitida.");
                }
                else
                {
                    Console.WriteLine($"Resultado: {n1 / n2}");
                }
                break;
        }

        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}