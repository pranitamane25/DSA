public class CharFrequency{
    public static void Main(string[] args){

        string str="Programming";
        Dictionary<char,int> Frequency =new Dictionary<char,int>();
        foreach(char ch in str)
        {
            if (Frequency.ContainsKey(ch))
            {
                Frequency[ch]++;
            }
            else
            {
                Frequency.Add(ch,1);
            }
        }
        foreach(var item in Frequency)
        {
            Console.WriteLine(item.Key+" "+item.Value);
        }
    }
}