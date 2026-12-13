namespace _1__Single_Responsiblity_Principle___SRP;


// Single Responsibility Principle (SRP): A class should have only one reason to change.
//
// Why would a class ever change?
// Classes change when business requirements evolve or bugs are fixed. "One reason to change" means a class
// should only be modified when rules in its own specific business domain change—not when unrelated parts of the system change.
//
// For example, in JobVacancyManager_Wrong below, three completely different teams could force edits to this exact same file:
//   1. HR asks to add a new salaryRange field or rule to job vacancies.
//   2. Marketing asks to change the confirmation email template from plain text to HTML.
//   3. DevOps asks to write logs to a cloud service instead of a local file.
//
// When unrelated responsibilities live in one class, different teams edit the same file for unrelated reasons,
// increasing the risk of merge conflicts and accidentally breaking vacancy logic while updating an email template.
//
// Looking at the class name, JobVacancyManager should only handle core job vacancies.
// Instead, this class also handles applications, email notifications, and logging.
// This is called "low cohesion"—the methods inside this class do not serve the same responsibility.
//
// To fix this, we extract unrelated methods into dedicated classes so each class owns a single responsibility.
// Note: SRP is not about method count; it is about whether all methods in the class serve the same core purpose.
// (Check the refactored classes for the correct implementation.)


// parameters are just random
public class JobVacancyManager_Wrong
{
    public int CreateNewVacancy(string jobTitle, string jobDescription)
    {
        return -1;
    }

    public bool UpdateVacancy(int vacancyID, string jobTtile, string jobDescription)
    {
        return false;
    }

    
    public int AddApplication(string applicantName, int vacancyID)
    {
        return -1;
    }

    public bool RemoveApplication(string applicantName, int vacanyID)
    {
        return false;
    }
    
    
    private bool SendApplicationConfirmationMail(string applicantName, int vacanyID)
    {
        // mail service logic implementation here !!
        return false;
    }

    private bool SendApplicationRemovalMail(string applicantName, int vacanyID)
    {
        // mail service logic implementation here !!
        return false;
    }

    
    private void LogMessage(string message)
    {
        
    }
}