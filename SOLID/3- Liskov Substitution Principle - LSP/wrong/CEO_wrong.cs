namespace _3__Liskov_Substitution_Principle___LSP;

public class CEO_wrong : Employee_wrong
{
    
    // we implement the rule exception which violates LSP
    public override void Dismiss()
    {
        throw new InvalidOperationException("Cant Dismiss CEO!!");
        // or any other behavior of the expected one from Employee        
    }
}