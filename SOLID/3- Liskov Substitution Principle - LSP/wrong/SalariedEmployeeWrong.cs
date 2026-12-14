namespace _3__Liskov_Substitution_Principle___LSP;

public class SalariedEmployeeWrong : Employee_wrong
{
    // salary info for salaried emps
    public int BasicSalary { get; set; }
    public int Housing { get; set; }
    public int Transportation { get; set; }
}