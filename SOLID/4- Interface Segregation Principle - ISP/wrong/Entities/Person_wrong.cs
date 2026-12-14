namespace _4__Interface_Segregation_Principle___ISP.wrong.Entities;

public class Person_wrong : Entity_wrong
{
    public string Name { get; set; }
    public string LastName { get; set; }
    public DateOnly BirthDate { get; set; }
}