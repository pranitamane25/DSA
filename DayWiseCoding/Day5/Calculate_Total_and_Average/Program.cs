public class TotalAverage{
    public static void Main(string[] args){

        Console.WriteLine("Enter 1st subject marks:");
        double a=Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter 2nd subject marks:");
        double b=Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter 3rd subject marks:");
        double c=Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter 4th subject marks:");
        double d=Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter 5th subject marks:");
        double e=Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Total marks of the student:");
        double Total=a+b+c+d+e;
        Console.WriteLine(Total);

        Console.WriteLine("Average marks of student:");
        double Average=Total/5;
        Console.WriteLine(Average);

        if (Average >=90)
        {
            Console.WriteLine("Grade A");
        }
        else if(Average>=75)
        {
            Console.WriteLine("Grade B");          
        }
        else if(Average >=60)
        {
            Console.WriteLine("Grade C");
        }
        else if(Average >= 40)
        {
            Console.WriteLine("Grade D");
        }
        else 
        {
            Console.WriteLine("fail");
        }
    }
}