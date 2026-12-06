
using System;
using MyLibrary;

namespace Question1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();

            s.Display();

            int balance = 5000;
            int withdrawAmount = 7000;

            try
            {
                Console.WriteLine("Current Balance: " + balance);
                Console.WriteLine("Withdrawal Amount: " + withdrawAmount);

                if (withdrawAmount > balance)
                {
                    throw new InvalidOperationException(
                        "Insufficient balance! Withdrawal cannot be processed.");
                }

                balance -= withdrawAmount;

                Console.WriteLine("Withdrawal successful!");
                Console.WriteLine("Remaining Balance: " + balance);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Transaction Failed!");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction process completed.");
            }

            Console.WriteLine("Program completed.");
        }
    }
}
