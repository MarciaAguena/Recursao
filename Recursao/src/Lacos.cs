using System;
namespace Recursao
{
    public class Lacos
    {
        public static void imprime_n_ate_0(int n)
        {
            if (n == 0)
            {
                Console.WriteLine(n);
                return;
            }
            Console.Write(n + " ");
            imprime_n_ate_0(n - 1);
        }

        public static void imprime_0_ate_n(int n)
        {
            if (n == 0)
            {
                Console.Write(n + " ");
                return;
            }
            imprime_0_ate_n(n - 1);
            Console.Write(n + " ");
        }

        public static int conta_letra(String palavra, char letra)
        // Retorna a quantidade de vezes que a letra aparece na palavra
        {
            if (palavra.Length == 0)
            {
                return 0;
            }
            if (palavra[0] == letra)
            {
                return 1 + conta_letra(palavra.Substring(1), letra);
            }
            else
            {
                return conta_letra(palavra.Substring(1), letra);
            }
        }
    }
}