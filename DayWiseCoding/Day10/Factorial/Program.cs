public class Factorial{
    public static void Main(string[] args){

        Console.WriteLine("Enter the number");
        int num=Convert.ToInt32(Console.ReadLine());

        long Factorial=1;
        for(int i = 1; i <= num; i++)
        {
            Factorial=Factorial*i;
        }
        Console.WriteLine("Factorial of the number:"+Factorial);

    }
}