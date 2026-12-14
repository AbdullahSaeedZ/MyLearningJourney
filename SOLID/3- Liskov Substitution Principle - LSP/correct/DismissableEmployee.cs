namespace _3__Liskov_Substitution_Principle___LSP;

// as an abstract class
public abstract class DismissableEmployee : Employee_correct
{
    public bool IsDismissed { get; set; }
    public virtual void Dismiss()
    {
        IsDismissed = true;
    }
}