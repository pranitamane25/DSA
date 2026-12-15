public class ReverseString{
    public static void Main(string[] args){

        string str="rohit";
        string reverse="";

        for(int i = str.Length-1; i >=0; i--)
        {
            reverse=reverse+str[i];
        }

        Console.WriteLine(reverse);
    }

}