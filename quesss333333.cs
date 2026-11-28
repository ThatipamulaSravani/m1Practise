using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSample222
{
    public abstract class InsurancePolicy
    {
        public int PolicyNumber;
        public string customerName;
        public abstract double calculatePremium();
    }

    public class HealthPolicy : InsurancePolicy
    {
        public double BasePremium;
        public int Members;
        public override double calculatePremium()
        {
            if (BasePremium < 0 || Members <= 0)
                throw new NotImplementedException();
            return BasePremium + (500 * Members);
        }

    }
    public class MotorPolicy : InsurancePolicy
    {
        public double VehicleValue;
        public override double calculatePremium()
        {
            if (VehicleValue < 0)
                throw new NotImplementedException();
            return VehicleValue * 0.03;

        }
    }
    public class program
    {
        public static void Main(string[] args)
        {

            HealthPolicy Hp = new HealthPolicy { PolicyNumber = 2020, customerName = "Navdeep", BasePremium = 1000, Members = 2 };
            MotorPolicy Mp = new MotorPolicy { PolicyNumber = 2021, customerName = "deeps", VehicleValue = 100000 };
            InsurancePolicy[] policies = { Hp, Mp };
            foreach (InsurancePolicy p in policies)
            {
                Console.WriteLine(p.PolicyNumber);
                Console.WriteLine("Premium:" + p.calculatePremium());
            }
        }
    }

}

