using System;

namespace Lab18_Variant7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть кількість елементів масиву n = ");
            int n = int.Parse(Console.ReadLine());

            double[] arr = new double[n];

            Console.WriteLine("\nВведіть " + n + " дійсних чисел:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Елемент {i + 1} = ");
                arr[i] = double.Parse(Console.ReadLine().Replace('.', ','));
            }

            Console.Write("\nВведіть число C = ");
            double C = double.Parse(Console.ReadLine().Replace('.', ','));

            int countGreater = 0;
            for (int i = 0; i < n; i++)
            {
                if (arr[i] > C)
                    countGreater++;
            }

            int maxAbsIndex = 0;
            double maxAbsValue = Math.Abs(arr[0]);

            for (int i = 1; i < n; i++)
            {
                if (Math.Abs(arr[i]) > maxAbsValue)
                {
                    maxAbsValue = Math.Abs(arr[i]);
                    maxAbsIndex = i;
                }
            }

            double product = 1;
            for (int i = maxAbsIndex + 1; i < n; i++)
            {
                product *= arr[i];
            }

            double[] newArr = new double[n];
            int pos = 0;

            for (int i = 0; i < n; i++)
                if (arr[i] < 0)
                    newArr[pos++] = arr[i];

            for (int i = 0; i < n; i++)
                if (arr[i] >= 0)
                    newArr[pos++] = arr[i];

            Console.WriteLine("\nРЕЗУЛЬТАТИ ОДНОВИМІРНОГО МАСИВУ ");
            Console.WriteLine($"а) Кількість елементів, більших за {C} = {countGreater}");
            Console.WriteLine($"б) Добуток елементів після максимального за модулем = {product:F4}");
            Console.WriteLine("Перетворений масив (спочатку від’ємні, потім додатні):");
            foreach (double x in newArr)
                Console.Write(x + "  ");
            Console.WriteLine("\n");

            Console.WriteLine(" ДВОВИМІРНИЙ МАСИВ ");

            int[,] matrix = new int[4, 5];
            Random rand = new Random();

            Console.WriteLine("Згенерований масив 4×5:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    matrix[i, j] = rand.Next(-50, 51);
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            matrix[3, 2] = 2012;

            Console.Write("\nВведіть число a = ");
            int a = int.Parse(Console.ReadLine());
            matrix[1, 4] = a;

            Console.WriteLine("\nМасив після заміни:");
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 5; j++)
                    Console.Write(matrix[i, j] + "\t");
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}