namespace prac
{
    public class Program
    {
        static void Main(string[] args)
        {
            int[,] arr = new int[2, 3];

            Console.WriteLine("Enter the Elements:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    arr[i, j] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("Array elements are :");

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(arr[i, j] + " ");
                }
                Console.WriteLine();
            }

            int sum = 0;
            int max = arr[0, 0];
            Console.WriteLine("Enter the sum of all elements:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    sum = sum + arr[i, j];


                    if (arr[i, j] > max)
                    {

                        max = arr[i, j];
                    }

                }

            }
            Console.WriteLine("The Largest number :" + max);
            Console.WriteLine(sum);

            int r = 0;
            for (int i = 0; i < 2; i++)
            {
                int c = 0;
                for (int j = 0; j < 3; j++)
                {
                    c = c + arr[i, j];
                    Console.WriteLine("cols " + (j + 1) + "sum :" + c);

                }
                Console.WriteLine("Row " + (i + 1) + "sum :" + r);

            }


        }
    }
}