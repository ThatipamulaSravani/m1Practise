using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSample19
{
    public class Registration
    {
        public string Name;
        public static int Count = 0;
        public Registration(string name)
        {
            Name = name;
            Count++;
        }
    }
    public class program
    {
        public static void Main(string[] args)
        {
            Registration r1 = new Registration("Sravani");
            Registration r2 = new Registration("kevin");
            Registration r3 = new Registration("Deepika");
            Registration r4 = r1;

            r4.Name = "updated ravi";

            Console.WriteLine(r1.Name);
            Console.WriteLine(r2.Name);
            Console.WriteLine(r3.Name);
            Console.WriteLine("total registered people :" + Registration.Count);


        }
    }
}
