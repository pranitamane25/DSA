//Create a simple Employee Management program in C# using Object-Oriented Programming concepts.

public class Employee
{
    private double salary;

    public int Id{get;set;}
    public string Name{get;set;}

    public Employee(int id,string name)
    {
        Id=id;
        Name=name;
    }

    public double Salary
    {
        get{return salary;}
        set
        {
            if (value > 0)
            {
                salary=value;
            }
            else
            {
                Console.WriteLine("Invalid Salary");
            }
        }
    }
    

    public void DisplayDetails()
    {
        Console.WriteLine("Employee Id:"+Id);
        Console.WriteLine("Employee Name:"+Name);
        Console.WriteLine("Employee Salary:"+salary);
    }
}