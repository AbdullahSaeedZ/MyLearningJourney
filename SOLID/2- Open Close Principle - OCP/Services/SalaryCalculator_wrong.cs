using _2__Open_Close_Principle___OCP.Entities;

namespace _2__Open_Close_Principle___OCP.Services;

// Open/Closed Principle (OCP): Software entities (classes, modules, functions) should be 
// OPEN for extension, but CLOSED for modification.
 
// Imagine when our business first launches: we only have a base Employee class and SalariedEmployee,
// because full-time salaried staff are the only employees our business hires right now.
 
// Now, what happens in the future when the business grows and needs to add HourlyEmployee, and later InternEmployee?
// Without OCP, we create the new HourlyEmployee class, and then we have to come back to this existing
// SalaryCalculator_wrong class and add an "if" statement to check the employee type.
// Every single time the business introduces a new employee type, we are forced to open this already-tested,
// working class and shove in another "else if" branch—which quickly turns into a fragile mess and risks
// breaking existing salary logic that was already working in production.
 
// How do we solve this? We apply the Open/Closed Principle:
// Instead of hardcoding all employee types inside one calculator, we create a base contract (ISalaryCalculator_correct
// interface or abstract class) and CLOSE it for modification—meaning we will never touch it again when new types arrive.
// Then, whenever the business adds a new employee type in the future, we simply EXTEND the system by creating a brand-new
// dedicated calculator class (e.g., HourlySalaryCalculator_correct) and implementing that contract inside it.
 
// Result: Existing, working code stays untouched (Closed for modification), while new features plug in cleanly
// as separate classes (Open for extension).
 
// See the *_correct classes for the implementation.
public class SalaryCalculator_wrong
{
    public Employee Employee { get; set; }

    public SalaryCalculator_wrong(Employee e)
    {
        Employee = e;
    }

    public decimal Calculate()
    {
        if (Employee is SalariedEmployee salariedEmployee)
        {
            return salariedEmployee.BasicSalary + salariedEmployee.Housing + salariedEmployee.Transportation;
        }
        else if (Employee is HourlyEmployee hourlyEmployee)
        {
            return hourlyEmployee.HourlyRate * hourlyEmployee.Housing;
        }
        else // Intern
        {
            return 100;
        }
    }
}