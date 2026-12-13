using _2__Open_Close_Principle___OCP.Entities;

namespace _2__Open_Close_Principle___OCP.Services;

// 
// // This interface is CLOSED for modification, leaving the system OPEN for extension
// // whenever new employee pay structures are introduced.
public interface ISalaryCalculator_correct
{
    public decimal Calculate();
}