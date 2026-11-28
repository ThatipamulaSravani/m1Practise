using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestSample311
{
    sealed class PaymentReceipt
    {
        public string ReceiptNumber { get; }
        public double Amount { get; }
        public DateTime Date { get; }
        public PaymentReceipt(string number, double amount)
        {
            if (string.IsNullOrWhiteSpace(number) || amount < 0)
                throw new ArgumentException("Invalid receipt");
            ReceiptNumber = number;
            Amount = amount;
            Date = DateTime.Now;
        }
        public void Display()
        {
            Console.WriteLine("Receipt: " + ReceiptNumber);
            Console.WriteLine("Amount: " + Amount);
            Console.WriteLine("Date: " + Date);
        }
    }
    public class Program
    {
        static void ShowReceipt(PaymentReceipt receipt)
        {
            receipt.Display();
        }
        static void Main()
        {
            PaymentReceipt r1 = new PaymentReceipt("R101", 500);
            PaymentReceipt r2 = new PaymentReceipt("R102", 1000);
            ShowReceipt(r1);
            ShowReceipt(r2);
        }
    }
}
