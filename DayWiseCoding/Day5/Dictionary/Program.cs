namespace Collection.generic;
public class Dictionary{
    public static void Main(string[] args){

        Dictionary <int, string> numbers=new Dictionary<int, string>();

        numbers.Add(10,"Pranita");
        numbers.Add(11,"tejal");
        numbers.Add(12,"kirti");
        numbers.Add(13,"ruhi");

        foreach(var num in numbers)
        {
            Console.WriteLine($"Key:{num.Key}, Value:{num.Value}");
        }
    }
}