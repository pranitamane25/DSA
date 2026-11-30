public class CheckPrime{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter a number:");
        double number=Convert.ToDouble(Console.ReadLine());

        if (isPrime(number))
        {
            Console.WriteLine("Prime Number");
        }
        else
        {
            Console.WriteLine("Not prime number");
        }
    }
        public static bool isPrime(double number){
        if (number <= 1)
        {
           return false; 
        }

        for(int i=2;i< number; i++)
        {
            if (number % i == 0)
            {
                return false;
            }           
        }
        return true;
        }
     
    }
