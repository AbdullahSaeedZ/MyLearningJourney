namespace _3__Liskov_Substitution_Principle___LSP;

public class Employee_wrong
{
    public string Name { get; set; }
    public bool IsDismissed { get; set; }

    
    // since we want a special rule exception, this shouldnt be here, see *.correct classes
    public virtual void Dismiss()
    {
        IsDismissed = true;
    }
}