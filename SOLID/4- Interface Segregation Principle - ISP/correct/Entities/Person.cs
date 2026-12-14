namespace _4__Interface_Segregation_Principle___ISP.correct.Entities;

public class Person : Entity
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public DateOnly BirthDate { get; set; }
}