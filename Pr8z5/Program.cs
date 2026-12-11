using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите размер первой матрицы: ");
        int n1 = int.Parse(Console.ReadLine());

        int[] a = new int[n1 * n1];

        Console.WriteLine("Введите элементы первой матрицы:");

        for (int i = 0; i < a.Length; i++)
        {
            a[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Введите размер второй матрицы: ");
        int n2 = int.Parse(Console.ReadLine());

        int[] b = new int[n2 * n2];

        Console.WriteLine("Введите элементы второй матрицы:");

        for (int i = 0; i < b.Length; i++)
        {
            b[i] = int.Parse(Console.ReadLine());
        }

        int k1 = (int)Math.Sqrt(a.Length);
        int k2 = (int)Math.Sqrt(b.Length);

        int[,] matrixA = new int[k1, k1];
        int[,] matrixB = new int[k2, k2];

        // Заполнение первой матрицы
        for (int index = 0; index < k1 * k1; index++)
        {
            int row = index / k1;
            int col = index % k1;

            matrixA[row, col] = a[index];
        }

        // Заполнение второй матрицы
        for (int index = 0; index < k2 * k2; index++)
        {
            int row = index / k2;
            int col = index % k2;

            matrixB[row, col] = b[index];
        }

        int sumA = 0;
        int sumB = 0;

        // Сумма первой матрицы
        for (int i = 0; i < matrixA.GetLength(0); i++)
        {
            for (int j = 0; j < matrixA.GetLength(1); j++)
            {
                sumA += matrixA[i, j];
            }
        }

        // Сумма второй матрицы
        for (int i = 0; i < matrixB.GetLength(0); i++)
        {
            for (int j = 0; j < matrixB.GetLength(1); j++)
            {
                sumB += matrixB[i, j];
            }
        }

        Console.WriteLine("Сумма первой матрицы: " + sumA);
        Console.WriteLine("Сумма второй матрицы: " + sumB);

        if (sumA > sumB)
            Console.WriteLine("Первая матрица больше");
        else if (sumB > sumA)
            Console.WriteLine("Вторая матрица больше");
        else
            Console.WriteLine("Матрицы равны по сумме");
    }
}