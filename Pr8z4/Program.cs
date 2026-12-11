using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите размер первого массива: ");
        int n1 = int.Parse(Console.ReadLine());

        int[] a = new int[n1];

        Console.WriteLine("Введите элементы первого массива:");

        for (int i = 0; i < a.Length; i++)
        {
            a[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("Введите размер второго массива: ");
        int n2 = int.Parse(Console.ReadLine());

        int[] b = new int[n2];

        Console.WriteLine("Введите элементы второго массива:");

        for (int i = 0; i < b.Length; i++)
        {
            b[i] = int.Parse(Console.ReadLine());
        }

        int sumA = 0;
        int sumB = 0;

        // Сумма первого массива
        for (int i = 0; i < a.Length; i++)
        {
            sumA += a[i];
        }

        // Сумма второго массива
        for (int i = 0; i < b.Length; i++)
        {
            sumB += b[i];
        }

        Console.WriteLine("Сумма первого массива: " + sumA);
        Console.WriteLine("Сумма второго массива: " + sumB);

        if (sumA > sumB)
            Console.WriteLine("Первый массив больше");
        else if (sumB > sumA)
            Console.WriteLine("Второй массив больше");
        else
            Console.WriteLine("Суммы массивов равны");
    }
}