class Transaction 
{

    //Variables of the Transactions
    public string AccountNumber {get; set;}
    public string Type {get; set;}
    public double Amount {get; set;}
    public DateTime Date {get; set;}

    //Constructor
    public Transaction(string type, decimal amount)
    {
        Type = type;
        Ampunt = amount;
        Date = DateTime.Now;
    }

    public void ShowTransaction()
    {
        Console.WriteLine($"{Date} - {Type}: R{Amount}");
    }
}