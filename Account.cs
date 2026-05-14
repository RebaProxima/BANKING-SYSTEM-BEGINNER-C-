using System.Collections.Generic;

class Account
{
    //Declared variables and setter and getter functions;
    public string AccountNumber {get; set;}
    public string Name {get; set;}
    public double Balance {get; set;}
    public string AccountType {get; set;}

    //Declaring a list of Transactions
    public List<Transaction> Transactions { get; set;}

    //Create a constructor
    public Account(int accountNumber, string ownerName, decimal balance)
    {
        AccountNumber = accountNumber;
        Name = ownerName;
        Balance = balance;
        Transactions = new List<Transaction>();
    }
    
    public void ShowAccountInfo()
    {
        Console.WriteLine($"Account Number: {AccountNumber}");
        Console.WriteLine($"Owner Name: {OwnerName}");
        Console.WriteLine($"Balance: R{Balance}");
    }
}