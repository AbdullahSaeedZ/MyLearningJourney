using _5__Dependency_Inversion_Principle___DIP.correct.Entities;

namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public class JobApplicationManager : IJobApplicationManager
{
    // Stage 1 (DI without DIP — still coupled to concrete details):
    // Here we used Constructor Injection to remove `new Logger()` and `new MailSender()` from inside the methods,
    // which lowers coupling slightly, but the class still depends directly on low-level concrete types:
    /*
    private readonly Logger _logger;
    private readonly MailSender _mailSender;

    public JobApplicationManager(Logger logger, MailSender mailSender)
    {
        _logger = logger;
        _mailSender = mailSender;
    }
    */

    // Stage 2 (DI + DIP — loosely coupled via abstractions):
    // Now we combine Constructor Injection with abstractions (ILogger and IMailSender).
    // If requirements change from file logging to database logging, we simply pass a DatabaseLogger
    // from the factory/DI container—JobApplicationManager never needs to be edited or recompiled.
    // so inside here we dont cate about the low level logger that will be passed, we just use it
    private readonly ILogger _logger;
    private readonly IMailSender _mailSender;

    public JobApplicationManager(ILogger logger, IMailSender mailSender)
    {
        _logger = logger;
        _mailSender = mailSender;
    }

    public void AddApplication(Applicant applicant, int vacancyId)
    {
        Console.WriteLine($"New applicant applied for job vacancy #{vacancyId}");
        SendApplicationConfirmationMail(applicant, vacancyId);
        _logger.LogMessage($"Application received for job vacancy #{vacancyId}");
    }

    public void RemoveApplication(Applicant applicant, int vacancyId)
    {
        Console.WriteLine($"Applicant removed from job vacancy #{vacancyId}");
        SendApplicationRemovalMail(applicant, vacancyId);
        _logger.LogMessage($"Application removed for job vacancy #{vacancyId}");
    }

    private void SendApplicationConfirmationMail(Applicant applicant, int vacancyId)
    {
        _mailSender.Send("applicant@example.com", "Job Application Confirmation", $"Job application received for vacancy #{vacancyId}");
        Console.WriteLine($"Application confirmation mail sent to applicant `{applicant.FirstName}`");
    }

    private void SendApplicationRemovalMail(Applicant applicant, int vacancyId)
    {
        _mailSender.Send("applicant@example.com", "Job Application removal Confirmation", $"Job application removed for vacancy #{vacancyId}");
        Console.WriteLine($"Application removal confirmation mail sent to applicant `{applicant.FirstName}`");
    }
}