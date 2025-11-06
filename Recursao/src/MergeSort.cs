using System;
namespace Recursao
{
    public class MergeSort
    {
       public static void merge(int[] array, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] L = new int[n1];
            int[] R = new int[n2];

            for (int i = 0; i < n1; i++)
                L[i] = array[left + i];
            for (int j = 0; j < n2; j++)
                R[j] = array[mid + 1 + j];

            int k = left;
            int a = 0, b = 0;
            while (a < n1 && b < n2)
            {
                if (L[a] <= R[b])
                {
                    array[k] = L[a];
                    a++;
                }
                else
                {
                    array[k] = R[b];
                    b++;
                }
                k++;
            }

            while (a < n1)
            {
                array[k] = L[a];
                a++;
                k++;
            }

            while (b < n2)
            {
                array[k] = R[b];
                b++;
                k++;
            }
        }

        public static void sort(int[] array, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;

                sort(array, left, mid);
                sort(array, mid + 1, right);

                merge(array, left, mid, right);
            }
        }
    }
}