namespace _5__Dependency_Inversion_Principle___DIP.correct.Entities;
public class Person : Entity
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public DateOnly BirthDate { get; set; }
}