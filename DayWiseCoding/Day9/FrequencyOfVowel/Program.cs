public class program{
    public static void Main(string[] args){

        string str="education";

        Dictionary<char,int>vowels=new Dictionary<char, int>(){

        {'a',0},
        {'e',0},
        {'i',0},
        {'o',0},
        {'u',0}
        };

        foreach(char ch in str.ToLower())
        {
            if (vowels.ContainsKey(ch))
            {
                vowels[ch]++;
            }
        }

        foreach(var item in vowels)
        {
            Console.WriteLine(item.Key+" = "+item.Value);
        }
    }
}