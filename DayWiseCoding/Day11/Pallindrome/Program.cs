public class Pallindrome{
    public static void Main(string[] args){

        string str="nayan";
        string reverse = "";
        

        for(int i=str.Length-1; i >=0; i--)
        {
            reverse=reverse+str[i];
        }
        if (str == reverse)
        {
            Console.WriteLine("Pallindrome");
        }
        else
        {
            Console.WriteLine("Not pallindrome");
        }
    }
}