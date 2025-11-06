using System;
namespace Recursao
{
    public class Classicas
    {
        public static int fatorial(int n)
        {
            if (n == 0)
            {
                return 1;
            }
            return n * fatorial(n - 1);
        }
        public static double potencia(double n, int exp)
        {
            if (exp == 0)
            {
                return 1;
            }
            return n * potencia(n, exp - 1);
        }
        public static void main()
        {
            int fat = 10;
            double n = 5;
            int expoente = 3;
            Console.WriteLine(fatorial(fat));
            Console.WriteLine(potencia(n, expoente));
        }
    }
}