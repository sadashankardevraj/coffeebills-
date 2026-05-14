
using System;

namespace CoffeeBillingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            char choice;

            // Loop runs until user exits
            do
            {
                Console.Clear();

                // Input Customer Name
                Console.Write("Enter Customer Name: ");
                string customerName = Console.ReadLine();

                // Validate empty name
                while (string.IsNullOrWhiteSpace(customerName))
                {
                    Console.WriteLine("Name cannot be empty!");
                    Console.Write("Re-enter Customer Name: ");
                    customerName = Console.ReadLine();
                }

                // Input Number Of Coffee Bags with validation
                int numCoffeeBags;
                Console.Write("Enter Number Of Coffee Bags (1-200): ");

                while (!int.TryParse(Console.ReadLine(), out numCoffeeBags) || numCoffeeBags < 1 || numCoffeeBags > 200)
                {
                    Console.WriteLine("Invalid input! Enter a number between 1 and 200.");
                    Console.Write("Re-enter Number Of Coffee Bags: ");
                }

                // Input Reseller Option safely
                bool isReseller = false;
                Console.Write("Is Customer A Reseller? (y/n): ");
                string input = Console.ReadLine();

                if (!string.IsNullOrEmpty(input) && input.ToLower() == "y")
                {
                    isReseller = true;
                }

                // Determine price per bag
                double pricePerBag;

                if (numCoffeeBags < 6)
                    pricePerBag = 36;
                else if (numCoffeeBags < 16)
                    pricePerBag = 34.5;
                else
                    pricePerBag = 32.7;

                // Calculate total cost
                double totalCost = numCoffeeBags * pricePerBag;

                // Calculate discount
                double discount = 0;
                if (isReseller)
                {
                    discount = totalCost * 0.20;
                }

                // Final amount
                double finalAmount = totalCost - discount;

                // Display Bill
                Console.WriteLine("\n====================================");
                Console.WriteLine("            BILL RECEIPT            ");
                Console.WriteLine("====================================");
                Console.WriteLine($"Customer Name   : {customerName}");
                Console.WriteLine($"Coffee Bags     : {numCoffeeBags}");
                Console.WriteLine($"Price per Bag   : {pricePerBag:C}");
                Console.WriteLine($"Total Cost      : {totalCost:C}");
                Console.WriteLine($"Discount        : {discount:C}");
                Console.WriteLine("------------------------------------");
                Console.WriteLine($"Amount Payable  : {finalAmount:C}");
                Console.WriteLine("====================================");

                // Continue option
                Console.Write("\nPress Y to continue or any other key to exit: ");
                string continueInput = Console.ReadLine();

                if (!string.IsNullOrEmpty(continueInput))
                    choice = continueInput.ToLower()[0];
                else
                    choice = 'n';

            } while (choice == 'y');
        }
    }
}