using _5__Dependency_Inversion_Principle___DIP.wrong.Entities;

namespace _5__Dependency_Inversion_Principle___DIP.wrong.Services;

public class JobApplicationManager_wrong
{
    public void AddApplication(Applicant_wrong applicant, int vacancyId)
    {
        Console.WriteLine($"New applicant applied for job vacancy #{vacancyId}");

        SendApplicationConfirmationMail(applicant, vacancyId);

        // logger here is low level of the application manager which is the high level here
        // and same issue is present, cuz im relying on a detail instead of an abstraction
        // details are low level that can change then mess starts 
        var logger = new Logger_wrong();
        logger.LogMessage($"Application received for job vacancy #{vacancyId}");
    }

    public void RemoveApplication(Applicant_wrong applicant, int vacancyId)
    {
        Console.WriteLine($"Applicant removed from job vacancy #{vacancyId}");

        SendApplicationRemovalMail(applicant, vacancyId);

        var logger = new Logger_wrong();
        logger.LogMessage($"Application removed for job vacancy #{vacancyId}");
    }

    private void SendApplicationConfirmationMail(Applicant_wrong applicant, int vacancyId)
    {
        var mailSender = new MailSender_wrong();
        mailSender.Send("applicant@example.com", "Job Application Confirmation", $"Job application received for vacancy #{vacancyId}");

        Console.WriteLine($"Application confirmation mail sent to applicant `{applicant.FirstName}`");
    }

    private void SendApplicationRemovalMail(Applicant_wrong applicant, int vacancyId)
    {
        var mailSender = new MailSender_wrong();
        mailSender.Send("applicant@example.com", "Job Application removal Confirmation", $"Job application removed for vacancy #{vacancyId}");

        Console.WriteLine($"Application removal confirmation mail sent to applicant `{applicant.FirstName}`");
    }
}