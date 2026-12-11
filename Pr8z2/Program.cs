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

        int[,] matrix = new int[k, k];

        // Заполнение матрицы из массива
        for (int index = 0; index < k * k; index++)
        {
            int row = index / k;
            int col = index % k;

            matrix[row, col] = a[index];
        }

        int[] result = new int[matrix.GetLength(0)];

        // Поиск максимума и минимума каждой строки
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            int max = matrix[i, 0];
            int min = matrix[i, 0];

            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[i, j] > max)
                    max = matrix[i, j];

                if (matrix[i, j] < min)
                    min = matrix[i, j];
            }

            result[i] = max - min;
        }

        Console.WriteLine("Массив разностей:");

        for (int i = 0; i < result.Length; i++)
            Console.Write(result[i] + " ");
    }
}