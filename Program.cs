
using System;

public abstract class PaymentProcessor
{
    protected decimal Amount;

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine("Payment Amount: " + Amount);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // MODULE 1 - Payment Processing

        Console.WriteLine("========== MODULE 1 ==========");

        PaymentProcessor payment;

        payment = new CreditCardProcessor(5000);
        payment.ProcessPayment();
        payment.PrintReceipt();

        Console.WriteLine();

        payment = new PayPalProcessor(3000);
        payment.ProcessPayment();
        payment.PrintReceipt();

        // MODULE 2 - Sales Analytics

        Console.WriteLine("\n========== MODULE 2 ==========");


        Console.ReadLine();
    }
}
