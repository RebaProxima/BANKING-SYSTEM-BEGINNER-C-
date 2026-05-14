class Transaction 
{

    //Variables of the Transactions
    public string Type {get; set;}
    public decimal Amount {get; set;}
    public DateTime Date {get; set;}

    //Constructor
    public Transaction(string type, decimal amount)
    {
        Type = type;
        Amount = amount;
        Date = DateTime.Now;
    }

    public void ShowTransaction()
    {
        Console.WriteLine($"{Date} - {Type}: R{Amount}");
    }
}