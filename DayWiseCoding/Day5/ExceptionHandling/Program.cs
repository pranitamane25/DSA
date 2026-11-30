public class Exception{
    public static void Main(string[] args){

        try{

        Console.WriteLine("Enter the 1st number:");
        int num1=Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter the 2nd number:");
        int num2=Convert.ToInt32(Console.ReadLine());

        int Addition=num1+num2;
        int Subtarction=num1-num2;
        int Multiplication=num1*num2;
        int Division=num1/num2;

        Console.WriteLine("Addition:" +Addition);
        Console.WriteLine("subtarction:" +Subtarction);
        Console.WriteLine("multiplication:" +Multiplication);
        Console.WriteLine("Division:" +Division);
        }
        catch
        {
            Console.WriteLine("Exception occured");
        }
        finally
        {
            Console.WriteLine("Program executed");
        }

       
    }
}