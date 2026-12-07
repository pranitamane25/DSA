public class Prime{
    public static void Main(string[] args){
        Console.WriteLine("Enter a number:");
        int num=Convert.ToInt32(Console.ReadLine());
        bool isPrime=true;

        if (num <= 1)
        {
            isPrime= false;
        }
        else{

        for(int i = 2; i < num; i++)
        {
            if (num%i==0)
            {
                 isPrime=false;
                break;
            }
        }
        }
        if(isPrime){
            Console.WriteLine("Prime number");
        }
            else
            {
                Console.WriteLine("not prime");
            }
        }

        } 
    
