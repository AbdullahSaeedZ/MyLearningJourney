namespace _2__Open_Close_Principle___OCP.Entities;

public class SalariedEmployee : Employee
{
    // salary info for salaried emps
    public int BasicSalary { get; set; }
    public int Housing { get; set; }
    public int Transportation { get; set; }
}