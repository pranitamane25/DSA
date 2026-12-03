public class BankAccount{

    private double balance;

    public double Balance
    {
        get
        {
            return balance;
        }
    }
        public void deposit(double amount)
    {
        if(amount > 0)
        {
            balance+=amount;
            Console.WriteLine("Deposit successful");
        }
        else
        {
        Console.WriteLine("Invalid deposit amount");
        }
    }
    public void withdraw(double amount)
    {
        if (amount <=0)
        {
            Console.WriteLine("Invalid withdrawl amount");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient balance");
        }
        else
        {
            balance-=amount;
            Console.WriteLine("Withdrawl successful");
        }
    }

  
}