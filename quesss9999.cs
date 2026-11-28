using System;

namespace EmployeePerformance
{
    class Program
    {
        public int LinearSearch(int[] performanceScores, int size, int employeeID)
        {
            for (int i = 0; i < size; i++)
            {
                if ((i + 1) == employeeID)
                {
                    return performanceScores[i];
                }
            }
            return 0;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of employees");
            int size = int.Parse(Console.ReadLine());

            int[] performanceScores = new int[size];

            Console.WriteLine("Enter the performance scores of the employees");
            for (int i = 0; i < size; i++)
            {
                performanceScores[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Enter the employee ID to be searched");
            int employeeID = int.Parse(Console.ReadLine());

            Program obj = new Program();
            int result = obj.LinearSearch(performanceScores, size, employeeID);

            if (result != 0)
                Console.WriteLine("Performance score of employee ID " + employeeID + " is " + result);
            else
                Console.WriteLine("Performance score of employee ID " + employeeID + " not found");
        }
    }
}