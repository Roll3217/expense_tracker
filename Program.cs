using System;

namespace ExpenseTrackingModule
{
    class Expense
    {
        private string category;
        private double amount;

        // Constructor
        public Expense(string category, double amount)
        {
            this.category = category;
            this.amount = amount;
        }

        // Display Expense Details
        public void DisplayExpense()
        {
            Console.WriteLine("\n===== Expense Details =====");
            Console.WriteLine("Category : " + category);
            Console.WriteLine("Amount   : $" + amount);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("      EXPENSE TRACKING MODULE");
            Console.WriteLine("=================================");

            try
            {
                Console.Write("Enter Expense Category: ");
                string category = Console.ReadLine();

                Console.Write("Enter Expense Amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                if (amount < 0)
                {
                    throw new Exception("Expense amount cannot be negative.");
                }

                Expense expense = new Expense(category, amount);

                Console.WriteLine("\nExpense Added Successfully!");
                expense.DisplayExpense();
            }
            catch (FormatException)
            {
                Console.WriteLine("\nError: Please enter a valid numeric amount.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("\nError: " + ex.Message);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}