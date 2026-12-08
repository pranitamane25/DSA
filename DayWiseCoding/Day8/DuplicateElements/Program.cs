public class Program
{
    public static void Main(string[] args){

        int[] numbers={10,20,30,10,20,40,60};

        HashSet<int>arr=new HashSet<int>();
        
        Console.WriteLine("Duplicate elements:");

       foreach(int num in numbers)
        {
            if (!arr.Add(num))
            {
                Console.WriteLine(num);
            }
        }
    }
}