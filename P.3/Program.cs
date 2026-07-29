using System;
using System.Collections.Generic;
using System.Linq;

public class Expense
{
    public string Description { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }

    public Expense(string description, decimal amount, DateTime date)
    {
        Description = description;
        Amount = amount;
        Date = date;
    }

    public override string ToString()
    {
        return $"Date: {Date.ToShortDateString()}, Description: {Description}, Amount: {Amount:C}";
    }
}

public class ExpenseManager
{
    private List<Expense> expenses;

    public ExpenseManager()
    {
        expenses = new List<Expense>();
    }

    public void AddExpense(Expense expense)
    {
        if (expense == null)
        {
            throw new ArgumentNullException(nameof(expense), "Expense cannot be null.");
        }
        expenses.Add(expense);
        Console.WriteLine("Expense added successfully!");
    }

    public void ViewExpenses()
    {
        if (!expenses.Any())
        {
            Console.WriteLine("No expenses recorded yet.");
            return;
        }

        Console.WriteLine("\n--- Your Expenses ---");
        foreach (var expense in expenses.OrderBy(e => e.Date))
        {
            Console.WriteLine(expense);
        }
        Console.WriteLine("---------------------\n");
    }

    public decimal GetTotalExpenses()
    {
        return expenses.Sum(e => e.Amount);
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        ExpenseManager manager = new ExpenseManager();

        Console.WriteLine("Welcome to the Simple Expense Tracker!");

        while (true)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Add a new expense");
            Console.WriteLine("2. View all expenses");
            Console.WriteLine("3. View total expenses");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddExpensePrompt(manager);
                    break;
                case "2":
                    manager.ViewExpenses();
                    break;
                case "3":
                    Console.WriteLine($"\nTotal expenses: {manager.GetTotalExpenses():C}");
                    break;
                case "4":
                    Console.WriteLine("Exiting Expense Tracker. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    public static void AddExpensePrompt(ExpenseManager manager)
    {
        Console.Write("Enter expense description: ");
        string description = Console.ReadLine();

        decimal amount = 0;
        bool validAmount = false;

        
        while (!validAmount)
        {
            Console.Write("Enter amount (e.g., 50.75): ");
            string amountInput = Console.ReadLine();
            try
            {
                amount = decimal.Parse(amountInput);
                if (amount <= 0)
                {
                    Console.WriteLine("Amount must be a positive number.");
                }
                else
                {
                    validAmount = true;
                }
            }
            catch (FormatException)
            {
        
                Console.WriteLine("Invalid amount format. Please enter a number.");
            }
            catch (OverflowException)
            {
        
                Console.WriteLine("Amount is too large or too small.");
            }
            catch (Exception ex)
            {
        
                Console.WriteLine($"An unexpected error occurred: {ex.Message}");
            }
        }

        DateTime date = DateTime.Today;
        bool validDate = false;

        
        while (!validDate)
        {
            Console.Write($"Enter date (yyyy-MM-dd, press Enter for today [{DateTime.Today.ToShortDateString()}]): ");
            string dateInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(dateInput))
            {
                date = DateTime.Today;
                validDate = true;
            }
            else
            {
                try
                {
                    date = DateTime.Parse(dateInput);
                    validDate = true;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid date format. Please use yyyy-MM-dd.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
                }
            }
        }

        try
        {
            manager.AddExpense(new Expense(description, amount, date));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding expense: {ex.Message}");
        }
    }
}
