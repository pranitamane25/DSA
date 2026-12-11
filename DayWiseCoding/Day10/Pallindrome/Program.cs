public class Pallindrome{
    public static void Main(string[] args){
        int reverse=0;

        Console.WriteLine("Enter the number:");
        int num=Convert.ToInt32(Console.ReadLine());

        int original=num;

        while (num>0)
        {
            int digit=num%10;
            reverse=reverse*10+digit;
            num=num/10;

        }
        if (original == reverse)
        {
            Console.WriteLine("Pallindrome");
        }
        else
        {
            Console.WriteLine("Not pallindrome");
        }
    }
}