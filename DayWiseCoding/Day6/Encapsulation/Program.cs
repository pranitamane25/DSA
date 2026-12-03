public class Program
{
    public static void Main(string[] args)
    {
        BankAccount bank=new BankAccount();
        bank.deposit(1000);
        bank.withdraw(400);

        Console.WriteLine("Current Balance: " + bank.Balance);
    
    }
}