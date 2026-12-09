public class program{
    public static void Main(string[] args){

        List<int >numbers=new List<int>()
        {
            10,20,11,30,40,89
        };

        var result = numbers.Where(num=>num % 2 == 0);
            
        foreach(int num in result)
        {
            Console.WriteLine(num);
        }
    }
}