public class Freq{
    public static void Main(string[] args){

        int[] arr={10,20,30,40,12,34,20,30};

        Dictionary<int,int>freq=new Dictionary<int, int>();
        foreach(int num in arr)
        {
            if (freq.ContainsKey(num))
            {
                freq[num]=freq[num]+1;
            }
            else
            {
                freq.Add(num,1);
            }
        }
        foreach(var item in freq)
        {
            Console.WriteLine(item.Key + " = " + item.Value);
        }





    }
}