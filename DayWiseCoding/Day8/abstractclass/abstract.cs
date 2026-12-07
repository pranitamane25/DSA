using System.Drawing;
namespace ab;

public abstract class Shape
{
  public abstract double CalculateArea();
}
    public class Circle:Shape{   
           int r=10;
           public override double  CalculateArea()
    {
        double circle=3.14*10*10;
        return circle;      
    }        
    }    
    
    public class Rectangle:Shape{

        double length=10.0;
        double width=5;
        public override double CalculateArea()
        {
           double Rectangle=length*width;
           return Rectangle;
          

        }

        
    }
