using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TestSample1
{
    public class TestSample3
    {
        public static void Main(string[] args)
        {
            decimal[,] sales = { { 12000, 9000, 5000, 7000 }, { 8000, 11000, 6000, 9500 }, { 15000, 7000, 8500, 4000 } };
            decimal Highest = 0;
            decimal HighestTbranch = 0;
            for (int i = 0; i < 3; i++)
            {
                decimal Total = 0;
                for (int j = 0; j < 4; j++)
                {
                    Total += sales[i, j];
                }
                Console.WriteLine("Branch " + (i + 1) + " " + Total);
                if (Total > Highest)
                {
                    Highest = Total;
                    HighestTbranch = i + 1;
                }
            }
            Console.WriteLine("highest branch :" + HighestTbranch);

            Console.WriteLine("Enter rows {0-2} : ");
            int row = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter cols {0-3}: ");
            int cols = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(" enter the sales :");
            decimal amount = Convert.ToDecimal(Console.ReadLine());

            if (row >= 0 && row < 3 && cols >= 0 && cols < 4 && amount >= 0)
            {
                sales[row, cols] = amount;
                Console.WriteLine("sales updates sucessfully");
            }
            else
            {
                Console.WriteLine("Invalid");
            }
        }
    }
}
