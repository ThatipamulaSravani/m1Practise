
using System.Collections;

namespace genericaexample2
{
    public class GenericBasics
    {
        public static void Main(string[] args)
        {
            #region Draft
            int x = 0;
            x = x + 10;
            int[] ints = new int[5];

            ArrayList arrayList = new ArrayList();

            arrayList.Add(1);
            arrayList.Add("Hello");
            arrayList.Add(3.14);

            for (int i = 0; i < arrayList.Count - 1; i++)
            {
                Console.WriteLine(arrayList[i]);
            }

            Stack stack = new Stack();
            stack.Pop();


            List<int> integerList = new List<int>();

            integerList.Add(133);
            integerList.Add(452);
            integerList.Add(53);
            integerList.Add(64);
            integerList.Add(5555);

            integerList.Sort(); // Sort the list in ascending order

            for (int i = 0; i < integerList.Count; i++)
            {
                Console.WriteLine(integerList[i]);
            }


            List<DateTime> dateTimeList = new List<DateTime>();

            dateTimeList.Add(DateTime.Now);
            dateTimeList.Add(DateTime.Now.AddDays(-3));
            dateTimeList.Add(DateTime.Now.AddDays(5));
            dateTimeList.Add(DateTime.Now.AddDays(78));

            dateTimeList.Add(DateTime.Now);

            dateTimeList.Sort();

            List<string> commanList = new List<string>();

            commanList.Add("Hello");
            commanList.Add("World");
            commanList.Add("This is a test");

            #endregion

            Calculator<int> intCalculator = new Calculator<int>();
            intCalculator.Add(10, 20);

            Calculator<double> doubleCalculator = new Calculator<double>();
            doubleCalculator.Add(10.5, 20.5);
            Console.ReadLine();
        }
    }

    public class Calculator<T>
    {
        public T Add(T a, T b)
        {
            dynamic x = a;
            dynamic y = b;
            return x + y;
        }
        public T Subtract(T a, T b)
        {
            dynamic x = a;
            dynamic y = b;
            return x - y;
        }
        public T Multiply(T a, T b)
        {
            dynamic x = a;
            dynamic y = b;
            return x * y;
        }
        public T Divide(T a, T b)
        {
            dynamic x = a;
            dynamic y = b;
            return x / y;
        }

    }
}

