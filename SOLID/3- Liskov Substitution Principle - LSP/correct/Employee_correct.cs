namespace _3__Liskov_Substitution_Principle___LSP;

public class Employee_correct
{
    // Only properties/behaviors truly shared by EVERY employee (including the CEO) belong here.
    public string Name { get; set; }
}