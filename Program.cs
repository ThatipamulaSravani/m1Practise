using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestSample2111;

namespace TestSample266
{
    public class Employee
    {

        public int Id;
        public string Name;
        public string Email;
        public Employee(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }
        public virtual void Display()
        {
            Console.WriteLine(Id + " " + Name + " " + Email);
        }
    }
    class Manager : Employee
    {
        public string Department;
        public int TeamSize;
        public Manager(int id, string name, string email,
                       string dept, int size)
            : base(id, name, email)
        {
            if (size < 0)
                throw new ArgumentException("Invalid team size");
            Department = dept;
            TeamSize = size;
        }
        public override void Display()
        {
            base.Display();
            Console.WriteLine(Department + " " + TeamSize);
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Employee[] employees = { new Employee(101, "Ravi", "ravi@gmail.com"), new Employee(102, "Anu", "anu@gmail.com"), new Manager(103, "Kiran", "kiran@gmail.com", "HR", 5), new Manager(104, "Priya", "priya@gmail.com", "IT", 8) };
            foreach (Employee e in employees)
            {
                e.Display();
                Console.WriteLine();
            }
        }
    }
}
