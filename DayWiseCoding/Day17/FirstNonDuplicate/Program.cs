public class NonDuplicate{
    public static void Main(string[] args){
        int [] arr={10,20,10,30,40,50};

        for(int i = 0; i < arr.Length; i++)
        {
            int count=0;

            for(int j = 0; j < arr.Length; j++)
            {
                if (arr[i] == arr[j])
                {
                    count++;
                }
            }

            if (count == 1)
            {
                Console.WriteLine("First Non repeting element:" +arr[i]);
                break;
            }
        }
    }
}