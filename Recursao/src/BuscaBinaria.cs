using System;
using System.ComponentModel;
namespace Recursao
{
    public class BuscaBinaria
    {
        public static int buscaBinaria(int[] array, int x, int inicio, int fim)
        {
            int meio = (inicio + fim) / 2;
            if (array[meio] == x)
            {
                return meio;
            }
            if (fim == inicio)
            {
                return -1;
            }
            if (x < array[meio])
            {
                return buscaBinaria(array, x, inicio, meio - 1);
            }
            return buscaBinaria(array, x, meio + 1, fim);
        }
    }
}