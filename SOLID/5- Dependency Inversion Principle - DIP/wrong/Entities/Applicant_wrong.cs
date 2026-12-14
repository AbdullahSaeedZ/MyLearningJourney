using _5__Dependency_Inversion_Principle___DIP.correct.Entities;

namespace _5__Dependency_Inversion_Principle___DIP.wrong.Entities;

public class Applicant_wrong : Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
}