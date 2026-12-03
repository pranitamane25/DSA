public class ReverseString{
    public static void Main(string[] args)
    {
        
        Console.WriteLine("Enter the string");
        string str=Convert.ToString(Console.ReadLine());

        string reverse="";
        for(int i=str.Length-1;i>=0;i--)
        {
            reverse+=str[i];
        }
        Console.WriteLine("Reversed string:"+reverse);
              
    }
}