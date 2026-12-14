namespace _3__Liskov_Substitution_Principle___LSP;

class Program
{
    // =========================================================================
    // Liskov Substitution Principle (LSP):
    // Subtypes must be substitutable for their base types without altering the
    // correctness of the program or causing unexpected behavior.
    //
    // In simple terms: Any method that accepts a base class (e.g., Employee_wrong)
    // must work reliably no matter which derived subclass you pass into it.
    //
    // -------------------------------------------------------------------------
    // BEFORE LSP (Broken Hierarchy):
    //
    //                  [ Employee_wrong ]
    //                   + Name
    //                   + IsDismissed
    //                   + virtual Dismiss()
    //                          ▲
    //          ┌───────────────┼───────────────┐
    //          │               │               │
    //  [HourlyEmployee] [SalariedEmployee] [CEO_wrong]
    //                                       └── overrides Dismiss() -> throws Exception!
    //
    // The Problem:
    // Dismiss_wrong(Employee_wrong e) promises to dismiss ANY Employee_wrong passed to it.
    // Later, a new business rule states: "The CEO cannot be dismissed."
    // Because Dismiss() lives in the base Employee_wrong class, CEO_wrong inherits it
    // and is forced to override Dismiss() to throw an InvalidOperationException.
    // Now, substituting CEO_wrong where Employee_wrong is expected crashes the method—
    // directly violating LSP.
    //
    // -------------------------------------------------------------------------
    // AFTER LSP (Honest Hierarchy):
    //
    //                  [ Employee_correct ]
    //                   + Name
    //                          ▲
    //              ┌───────────┴───────────┐
    //              │                       │
    //       [ CEO_correct ]      [ DismissibleEmployee ]
    //                              + IsDismissed
    //                              + virtual Dismiss()
    //                                      ▲
    //                          ┌───────────┴───────────┐
    //                          │                       │
    //                [HourlyEmployee_correct] [SalariedEmployee_correct]
    //
    // How We Solved It:
    // We stripped Dismiss() (and IsDismissed) out of Employee_correct so the base class
    // only contains members truly shared by ALL employees—including the CEO.
    // Then, we introduced an intermediate DismissibleEmployee class for employees who
    // can actually be dismissed, and updated Dismiss_correct() to accept DismissibleEmployee.
    //
    // Result: Every subclass of DismissibleEmployee honors the Dismiss() contract without
    // surprises, and the compiler blocks passing CEO_correct at compile time.
    // =========================================================================

    public static void Dismiss_wrong(Employee_wrong e)
    {
        e.Dismiss();
        Console.WriteLine($"Employee {e.Name} has been dismissed.");
    }

    static void Main(string[] args)
    {
        // --- 1. Violating LSP ---
        Employee_wrong employee = new HourlyEmployeeWrong();
        employee.Name = "Abdullah";
        Dismiss_wrong(employee);

        employee = new SalariedEmployeeWrong();
        employee.Name = "Yasser";
        Dismiss_wrong(employee);

        // CEO_wrong inherits from Employee_wrong, so the compiler allows passing it here,
        // but it explodes at runtime because CEOs cannot be dismissed (LSP Violation).
        employee = new CEO_wrong();
        employee.Name = "Nora";
        Dismiss_wrong(employee); // Throws InvalidOperationException!


        // --- 2. Following LSP ---
        // Dismiss_correct accepts DismissibleEmployee, guaranteeing that every subtype
        // passed into it supports dismissal with zero unexpected behavior.
        DismissableEmployee dismissibleEmp = new HourlyEmployee_correct();
        dismissibleEmp.Name = "Abdullah";
        Dismiss_correct(dismissibleEmp);

        dismissibleEmp = new SalariedEmployee_correct();
        dismissibleEmp.Name = "Yasser";
        Dismiss_correct(dismissibleEmp);

        // Second line of defense (Compile-Time Safety):
        // CEO_correct inherits from Employee_correct, NOT DismissibleEmployee.
        // Uncommenting the lines below causes a compile-time error before the app even runs:
        
        // dismissibleEmp = new CEO_correct(); // Compile Error: Cannot implicitly convert type 'CEO_correct' to 'DismissibleEmployee'
        // Dismiss_correct(dismissibleEmp);
    }
    
    public static void Dismiss_correct(DismissableEmployee e)
    {
        e.Dismiss();
        Console.WriteLine($"Employee {e.Name} has been dismissed.");
    }
}