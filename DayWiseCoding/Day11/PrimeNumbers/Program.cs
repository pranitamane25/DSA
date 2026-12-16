public class Prime{
    public static void Main(string[] args){

        int[] arr={1,2,3,4,5,6,7,8,9,11,13,17,19};

        for(int i = 0; i < arr.Length; i++)
        {
             int num=arr[i];
             int count=0;

             for(int j = 1; j <= num; j++)
            {
                if (num % j == 0)
                {
                    count++;
                }
            }
            if (count == 2)
            {
                Console.WriteLine(num);
            }           
        }
    }
}