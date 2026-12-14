namespace _3__Liskov_Substitution_Principle___LSP;

public class CEO_correct : Employee_correct
{
    // we dont implement the rule exception which violates LSP here,
    // we just inherit the base Employee class which has no dismiss method
    // this way we excepted CEO from being dismissed, 
    // and all other employees can be dismissed by inheriting Dismissable class which inherits Employee class
    // this way we avoided violating LSP
}