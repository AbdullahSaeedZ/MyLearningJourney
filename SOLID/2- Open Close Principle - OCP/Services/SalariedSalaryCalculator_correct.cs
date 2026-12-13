namespace _2__Open_Close_Principle___OCP.Services;
using _2__Open_Close_Principle___OCP.Entities;

public class SalariedSalaryCalculator_correct : ISalaryCalculator_correct
{
    public SalariedEmployee Employee { get; set; }
    public SalariedSalaryCalculator_correct(SalariedEmployee e)
    {
        Employee = e;
    }

    public decimal Calculate()
    {
        return Employee.BasicSalary * Employee.Housing * Employee.Transportation;
    }
}