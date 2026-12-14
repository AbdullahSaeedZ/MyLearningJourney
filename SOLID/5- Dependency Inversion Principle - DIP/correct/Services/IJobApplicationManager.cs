using _5__Dependency_Inversion_Principle___DIP.correct.Entities;

namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public interface IJobApplicationManager
{
    void AddApplication(Applicant applicant, int vacancyId);
    void RemoveApplication(Applicant applicant, int vacancyId);
}