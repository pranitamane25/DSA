public class program{
    public static void Main(string[] args){

        List<int>numbers=new List<int>
        {
            2,3,4,5,6,7
        };

        var result = numbers.Select(n => n * n);
         
        foreach(int num in result)
        {
           Console.WriteLine(num);
        }
        
    }
}