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

        // Сортировка по убыванию
        for (int i = 0; i < size - 1; i++)
        {
            for (int j = i + 1; j < size; j++)
            {
                if (a[i] < a[j])
                {
                    int temp = a[i];
                    a[i] = a[j];
                    a[j] = temp;
                }
            }
        }

        int[,] matrix = new int[k, k];

        int index = 0;

        // Горизонтальная змейка
        for (int i = k - 1; i >= 0; i--)
        {
            if ((k - 1 - i) % 2 == 0)
            {
                for (int j = k - 1; j >= 0; j--)
                {
                    matrix[i, j] = a[index];
                    index++;
                }
            }
            else
            {
                for (int j = 0; j < k; j++)
                {
                    matrix[i, j] = a[index];
                    index++;
                }
            }
        }

        Console.WriteLine("Матрица:");

        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
                Console.Write(matrix[i, j] + "\t");

            Console.WriteLine();
        }
    }
}