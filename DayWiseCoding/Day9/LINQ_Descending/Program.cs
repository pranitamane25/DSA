public class program{
    public static void Main(string[] args){

        List<int> numbers=new List<int>
        {
            10,20,30,40,50,60
        };

        var result = numbers.OrderByDescending(n => n);
            
        foreach(int num in result)
        {
            Console.WriteLine(num);
        }
    }
}