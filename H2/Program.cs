using System.Text;

namespace H2
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = UTF8Encoding.UTF8;
            const int row = 10, col = 10;
            int left = 0, right = col - 1;
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if (j <= left && j >= right) // Б, Г
                    //if (j >= left && j <= right) // И, Д, В
                    //if (j >= left && j >= right) //К, З, A, Е
                    //if (j <= left && j <= right) // Ж
                    {
                        Console.Write($"* ");
                    }
                    else if (j <= left && j <= right) //Б, И, Е, Ж, И, Б
                    //else if (j <= left && j >= right) //K, Г, Д
                    //else if (j >= left && j >= right) //З
                    //else if (j >= left && j <= right) //A, В
                    {
                        Console.Write($"* ");
                    }
                    else
                    {
                        Console.Write($"  ");
                    }
                }
                left++;
                right--;
                Console.WriteLine();
            }
            Console.ReadKey();
        }
    }
}
