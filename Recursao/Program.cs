using Recursao;
public class Program
{
    public static void Main(string[] args)
    {
        //Classicas.main();
        //Lacos.imprime_n_ate_0(10);
        //Lacos.imprime_0_ate_n(10);
        //Console.WriteLine(Lacos.conta_letra("banana", 'a'));
        Console.WriteLine(Parenteses.verifica("(()())"));
        Console.WriteLine(Parenteses.verifica("(()(())"));

        int[] numeros = { 1, 12, 24, 36, 48, 60, 72, 84, 96 };
        //Console.WriteLine(BuscaBinaria.buscaBinaria(numeros, 36, 0, numeros.Length - 1));
        //Console.WriteLine(BuscaBinaria.buscaBinaria(numeros, 30, 0, numeros.Length - 1));
        int[] array = { 38, 27, 43, 3, 9, 82, 10 };
        //MergeSort.sort(array, 0, array.Length - 1);
        //Console.WriteLine(string.Join(", ", array));
        //TorreHanoi.hanoi(3, 'A', 'B', 'C');
    }
}