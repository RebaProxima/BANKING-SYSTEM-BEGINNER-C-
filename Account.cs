class Account
{
    public string AccountNumber {get; set;}
    public string Name {get; set;}
    public double Balance {get; set;}
    public string AccountType {get; set;}

    List<Account> accounts = new List<Account>();
}