//Create a List of 5 employee names. Add one new employee, 
// remove one employee and print the remaining names.

public class List{
    public static void Main(string[] args)
    {
        List<string>names=new List<string>(){"pranita","kirti","tejal"};

        names.Add("shruti");

        names.Remove("tejal");

       foreach(string n in names)
        {
            Console.WriteLine(n);
        }
    }
}