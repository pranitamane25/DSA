public class program{
    public static void Main(string[] args){
        List<int> numbers=new List<int>
        {
            10,20,30,40,50
        };

        var result=numbers.FirstOrDefault(n=>n>25);      
            Console.WriteLine(result);
        
    }
}