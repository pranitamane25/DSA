public class SumAverage{
    public static void Main(string[] args){

        int[] arr={10,20,30,40,50,60,70,80,90,100};

        int sum=0;
        int largest=arr[0];

         for(int i = 0; i < arr.Length; i++)
        {  
            sum=sum+arr[i];
            if (arr[i] > largest)
            {
                largest=arr[i];
            }           
        }
       double Average=(double)sum/arr.Length;

        Console.WriteLine(sum);
        Console.WriteLine(Average);
        Console.WriteLine(largest);
      
    }
}