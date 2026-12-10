public class program
{

    delegate int Calculate(int a,int b);
    public static void Main(string[] args)
    {

        Calculate obj=new Calculate(add);
        Calculate obj1=new Calculate(subtract);

        Console.WriteLine("Addition:" +obj(10,20));
        Console.WriteLine("Subtraction:"+ obj1(15,10));
        
    }
         

        public static int add(int a,int b)
    {
        return a+b;        
    }

    public static int subtract(int a,int b)
    {
       return a-b;
    }
    }

