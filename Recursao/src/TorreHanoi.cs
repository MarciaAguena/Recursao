using System;
namespace Recursao
{
    public static class TorreHanoi
    {
        public static void hanoi(int n, char origem, char destino, char auxiliar)
        {
            if (n == 1)
            {
                Console.WriteLine($"Mover disco 1 de {origem} para {destino}");
                return;
            }
            hanoi(n - 1, origem, auxiliar, destino);
            Console.WriteLine($"Mover disco {n} de {origem} para {destino}");
            hanoi(n - 1, auxiliar, destino, origem);
        }
    }
}