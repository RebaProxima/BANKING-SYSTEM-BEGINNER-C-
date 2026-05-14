using System.Collections.Generic;

public class BankService
{
    //List of accounts
      private List<Account> accounts = new List<Account>();
      private int nextAccountNumber = 1001;

      //Method to create an account
      public void CreateAccount()
    {
        //Name of account
        Console.Write("Enter owner name: ");
        string name = Console.ReadLine();

        //The balance
        Console.Write("Enter opening balance: R");
        decimal balance = decimal.Parse(Console.ReadLine());

        //Create an account 
        Account account = new Account(nextAccountNumber, name, balance);

        //Add transactions
        account.Transactions.Add(new Transaction("Opening Balance", balance));
        accounts.Add(account);

        Console.WriteLine("Account created successfully!");
        Console.WriteLine($"Your account number is: {nextAccountNumber}");

        //Next account
        nextAccountNumber++;
    }

    //Method to Deposit
    public void Deposit()
    {
        //locate the account
        Account account = FindAccount();

        //If there is no account
        if(account == null)
        {
            Console.WriteLine("Account not found");
            return;
        }

        Console.Write("Enter deposit amount: R");
        decimal amount = decimal.Parse(Console.ReadLine());

        //Cash cannot be negative
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be greater than 0.");
            return;
        }

        //Add towards the balance
        account.Balance += amount;
        account.Transactions.Add(new Transaction("Deposit", amount));

        //New balance
        Console.WriteLine("Deposit successful.");
        Console.WriteLine($"New balance: R{account.Balance}");


    }

    //Method to withdraw
    public void Withdraw()
    {
        
    }

    //Helper functions
    //Fina an account
    private Account FindAccount()
    {
        Console.Write("Enter the account number");
        int accountNumber = int.Parse(Console.ReadLine());

        foreach(Account account in accounts)
        {
            if(account.accountNumber == accountNumber)
            {
                return account;
            }
        }
    }

}