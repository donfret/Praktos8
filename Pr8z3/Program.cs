using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите размер матрицы N: ");
        int n = int.Parse(Console.ReadLine());

        int[] a = new int[n * n];

        Console.WriteLine("Введите элементы массива:");

        for (int i = 0; i < a.Length; i++)
        {
            a[i] = int.Parse(Console.ReadLine());
        }

        int k = (int)Math.Sqrt(a.Length);
        int size = k * k;

        int count = 0;

        // Считаем количество элементов, делящихся на 3
        for (int index = 0; index < size; index++)
        {
            if (a[index] % 3 == 0)
                count++;
        }

        int[] result = new int[count];

        int p = 0;

        // Формируем новый массив
        for (int index = 0; index < size; index++)
        {
            if (a[index] % 3 == 0)
            {
                result[p] = a[index];
                p++;
            }
        }

        Console.WriteLine("Элементы, которые делятся на 3:");

        for (int i = 0; i < result.Length; i++)
            Console.Write(result[i] + " ");
    }
}