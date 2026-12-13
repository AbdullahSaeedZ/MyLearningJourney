using _2__Open_Close_Principle___OCP.Entities;

namespace _2__Open_Close_Principle___OCP.Services;

public class InternSalaryCalculator_correct : ISalaryCalculator_correct
{
    public InternEmployee Employee { get; set; }
    public InternSalaryCalculator_correct(InternEmployee e)
    {
        Employee = e;
    }

    public decimal Calculate()
    {
        return Employee.DailyRate * Employee.Housing;
    }
    
}