using _5__Dependency_Inversion_Principle___DIP.correct.Entities;

namespace _5__Dependency_Inversion_Principle___DIP.wrong.Entities;
public class Person_wrong : Entity
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public DateOnly BirthDate { get; set; }
}