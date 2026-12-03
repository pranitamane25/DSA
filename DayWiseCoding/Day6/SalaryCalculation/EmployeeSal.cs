public class EmployeeSal{

   public int Id;
   public string Name;
    public double MonthlySalary;

    public EmployeeSal(int id, string name,double monthlySalary)
    {
        Id=id;
        Name=name;
        MonthlySalary=monthlySalary;
    }

    public double CalculateAnnualSalary()
    {
        return MonthlySalary*12;
     

    }

    



}