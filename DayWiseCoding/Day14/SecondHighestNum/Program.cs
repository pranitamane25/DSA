public class SecondLargest{

    public static void Main(string[] args){

        int[] arr={10,20,30,40,70};

        int largest=int.MinValue;
        int SecondLargest=int.MinValue;

        foreach(int num in arr)
        {
            if (num > largest)
            {
                SecondLargest=largest;
                largest=num;
            }
            else if(num>SecondLargest && num<largest)
            {
                SecondLargest=num;
            }
        }
        Console.WriteLine(SecondLargest);

    }
}