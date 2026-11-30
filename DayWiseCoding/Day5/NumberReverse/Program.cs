public class Reverse
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter the Number:");
        int Number=Convert.ToInt32(Console.ReadLine());
        
        int Reverse=0;

        while (Number > 0)
        {
            int remainder=Number%10;
            Reverse=Reverse*10+remainder;
            Number=Number/10;
        }
        Console.WriteLine("Reverse number:" + Reverse);
    }
}