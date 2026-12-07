using ab;
public class Program
{
    public static void Main(string[] args)
    {
         Circle circle =new Circle();
         Console.WriteLine("Circle area:"+circle.CalculateArea());

          Rectangle rectangle=new Rectangle();
         Console.WriteLine("Rectangle area:"+rectangle.CalculateArea());
    }
}