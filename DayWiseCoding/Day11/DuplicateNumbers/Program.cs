public class Duplicate{
    public static void Main(string[] args){
        int[] arr={10,20,30,40,50,30,40,70};

        for(int i = 0; i < arr.Length; i++)
        {      
        for(int j=i + 1; j < arr.Length; j++)
        {
                if (arr[i] == arr[j])
                {
                    Console.WriteLine(arr[i]);
                }
        }
    }
    }
}