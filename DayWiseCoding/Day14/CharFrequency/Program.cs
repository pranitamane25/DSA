public class CharFreq{
    public static void Main(string[] args){

         Dictionary<char,int>Freq=new Dictionary<char,int>();
         string str="Programming";

         foreach(char ch in str)
        {
            if (Freq.ContainsKey(ch))
            {
                Freq[ch]++;
            }
            else
            {
                Freq.Add(ch,1);
            }
        }
        foreach(var item in Freq)
        {
            Console.WriteLine(item.Key+  " :" +item.Value);
        }

    
    }
}