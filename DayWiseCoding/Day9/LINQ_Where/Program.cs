public class Where{
    public static void Main(string[] args){

        List<int>numbers=new List<int>()
        {
            10,20,30,40,50,60,70
        };

        var result=numbers.Where(n=>n>40);

        foreach(int num in result)
        {
            Console.WriteLine(num);
        }


    }
}