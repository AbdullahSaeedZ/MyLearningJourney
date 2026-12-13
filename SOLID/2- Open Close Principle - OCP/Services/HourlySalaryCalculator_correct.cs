namespace _2__Open_Close_Principle___OCP.Services;
using _2__Open_Close_Principle___OCP.Entities;

public class HourlySalaryCalculator_correct : ISalaryCalculator_correct
{
    public HourlyEmployee Employee { get; set; }
    public HourlySalaryCalculator_correct(HourlyEmployee e)
    {
        Employee = e;
    }

    public decimal Calculate()
    {
        return Employee.HourlyRate * Employee.Housing;
    }
}