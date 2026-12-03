public class program
{
    public static void Main(string[] args)
    {
        EmployeeSal emp=new EmployeeSal(10,"pranita",10000);


        Console.WriteLine("Id:"+ emp.Id);
        Console.WriteLine("Name:"+ emp.Name);
        Console.WriteLine("Monthly saalry:"+ emp.MonthlySalary);

        double AnnualSalary=emp.CalculateAnnualSalary();
        Console.WriteLine("Anuual salary:"+AnnualSalary);  
        }      
    }
