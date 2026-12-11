using System;

namespace Week1_CSharpFundamentals
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables & Data Types
            string appTitle = "Week 1: C# Fundamentals Console App";
            int maxAttempts = 3;
            bool isRunning = true;

            Console.WriteLine($"=== {appTitle} ===");

            // Loops & Conditions
            while (isRunning)
            {
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Salary & Tax Calculator");
                Console.WriteLine("2. Multiplication Table Generator");
                Console.WriteLine("3. Number Guessing Mini-Game");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunSalaryCalculator();
                        break;
                    case "2":
                        RunMultiplicationTable();
                        break;
                    case "3":
                        RunGuessingGame(maxAttempts);
                        break;
                    case "0":
                        isRunning = false;
                        Console.WriteLine("Exiting application. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        // Methods
        static void RunSalaryCalculator()
        {
            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine() ?? "Employee";

            Console.Write("Enter Monthly Gross Salary: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal grossSalary) && grossSalary >= 0)
            {
                decimal taxRate = grossSalary > 5000 ? 0.15m : (grossSalary > 2500 ? 0.10m : 0.05m);
                decimal taxAmount = grossSalary * taxRate;
                decimal netSalary = grossSalary - taxAmount;

                Console.WriteLine($"\n--- Payslip for {name} ---");
                Console.WriteLine($"Gross Salary: {grossSalary:C}");
                Console.WriteLine($"Tax ({taxRate:P0}): {taxAmount:C}");
                Console.WriteLine($"Net Salary:   {netSalary:C}");
            }
            else
            {
                Console.WriteLine("Invalid salary amount entered.");
            }
        }

        static void RunMultiplicationTable()
        {
            Console.Write("Enter a number: ");
            if (int.TryParse(Console.ReadLine(), out int num))
            {
                for (int i = 1; i <= 10; i++)
                {
                    Console.WriteLine($"{num} x {i} = {num * i}");
                }
            }
            else
            {
                Console.WriteLine("Invalid integer.");
            }
        }

        static void RunGuessingGame(int attempts)
        {
            int secretNumber = new Random().Next(1, 11);
            Console.WriteLine($"Guess the number between 1 and 10 (You have {attempts} attempts):");

            for (int i = 1; i <= attempts; i++)
            {
                Console.Write($"Attempt {i}: ");
                if (int.TryParse(Console.ReadLine(), out int guess))
                {
                    if (guess == secretNumber)
                    {
                        Console.WriteLine("Correct! You guessed it!");
                        return;
                    }
                    Console.WriteLine(guess < secretNumber ? "Too low!" : "Too high!");
                }
            }
            Console.WriteLine($"Out of attempts! The number was {secretNumber}.");
        }
    }
}
