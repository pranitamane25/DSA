public class Program{
    public static void Main(string[] args)
    {

        Employee emp=new Employee(101,"Pranita");
        emp.Salary=5000;
        emp.DisplayDetails();
        emp.Salary=-5000;
        emp.DisplayDetails();
        
    }
}