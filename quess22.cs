using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSample55
{
    public class Employee
    {
        public string Name;
        public int? Age;
        public decimal? Bonus;
        public DateTime? JoiningDate;
    }
    class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee
            {
                Name = "John",
                Age = 25,
                Bonus = null,
                JoiningDate = new DateTime(2023, 5, 10)
            };
            Employee emp2 = new Employee
            {
                Name = "Sam",
                Age = 30,
                Bonus = 0,
                JoiningDate = null
            };
            Employee emp3 = new Employee
            {
                Name = "David",
                Age = 28,
                Bonus = 5000,
                JoiningDate = new DateTime(2022, 8, 15)
            };
            emp1.Bonus = 2000;

            Validate(emp1);
            Validate(emp2);
            Validate(emp3);
            Console.WriteLine("Employee Report : ");
            ShowEmployee(emp1);
            ShowEmployee(emp2);
            ShowEmployee(emp3);
            decimal totalBonus = 0;
            if (emp1.Bonus.HasValue) totalBonus += emp1.Bonus.Value;
            if (emp2.Bonus.HasValue) totalBonus += emp2.Bonus.Value;
            if (emp3.Bonus.HasValue) totalBonus += emp3.Bonus.Value;
            Console.WriteLine("\nTotal Known Bonus = " + totalBonus);
        }
        static void Validate(Employee emp)
        {
            if (emp.Age.HasValue && emp.Age < 0)
            {
                Console.WriteLine("Invalid Age for " + emp.Name);
            }
            if (emp.Bonus.HasValue && emp.Bonus < 0)
            {
                Console.WriteLine("Invalid Bonus for " + emp.Name);
            }
        }
        static void ShowEmployee(Employee emp)
        {
            string age = emp.Age.HasValue ? emp.Age.ToString() : "Missing";
            string bonus = emp.Bonus.HasValue ? emp.Bonus.ToString() : "Missing";
            string joiningDate = emp.JoiningDate.HasValue ? emp.JoiningDate.Value.ToShortDateString() : "Missing";
            Console.WriteLine("Name: " + emp.Name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Bonus: " + bonus);
            Console.WriteLine("Joining Date: " + joiningDate);
            Console.WriteLine();
        }
    }
}