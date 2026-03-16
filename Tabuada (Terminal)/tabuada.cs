using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite um número para ver a sua tabuada: ");
        
        // Lendo a entrada e convertendo para inteiro
        if (int.TryParse(Console.ReadLine(), out int numero))
        {
            Console.WriteLine($"\n--- Tabuada do {numero} ---");
            
            // Laço de 1 a 10
            for (int i = 1; i <= 10; i++)
            {
                int resultado = numero * i;
                Console.WriteLine($"{numero} x {i} = {resultado}");
            }
            
            Console.WriteLine("--------------------------");
        }
        else
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }

        // Mantém o console aberto até uma tecla ser pressionada
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}