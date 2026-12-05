public class Pallindrome{
    public static void Main(string[] args){

        Console.WriteLine("Enter the string:");
        string str=Convert.ToString(Console.ReadLine());
       string reverse="";

        for(int i = str.Length - 1; i >= 0; i--)
        {
            reverse+=str[i];
        }

        if (str == reverse)
        {
            Console.WriteLine("Pallindrome");
        }
        else
        {
            Console.WriteLine("Not Pallindrome");
        }

    }
}