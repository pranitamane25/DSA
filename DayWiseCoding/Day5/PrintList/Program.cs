public class List{
    public static void Main(string[] args){

        List<int> numbers=new List<int>();

        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Add(40);

        numbers.Count();
        numbers.Contains(10);
        numbers.Insert(0,10);


        foreach(int number in numbers)
        {
            Console.WriteLine(number);
        }
    }
}