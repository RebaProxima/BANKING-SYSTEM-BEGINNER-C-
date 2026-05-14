using System;

public class Program
{
    public static void Main(string[] args)
    {
        
        BankService bankService = new BankService();

        bool running = true;

        while(running)
        {
            Console.WriteLine();
            Console.WriteLine("____ SIMPLE BANKING SYSTEM ____");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit Money");
            Console.WriteLine("3. Withdraw Money");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Show Account Details");
            Console.WriteLine("6. Show Transaction History");
            Console.WriteLine("7. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    bankService.CreateAccount();
                    break;

                case "2":
                    bankService.Deposit();
                    break;

                case "3":
                    bankService.Withdraw();
                    break;

                case "4":
                    bankService.CheckBalance();
                    break;

                case "5":
                    bankService.ShowAccountDetails();
                    break;

                case "6":
                    bankService.ShowTransactionHistory();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine("Thank you for using the banking system.");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;

            }
        }

    }
}