namespace _5__Dependency_Inversion_Principle___DIP.correct.Services;

public class JobApplicationManagerFactory
{
    // return type is the abstraction, not the low level detail again,
    // we push the low level details as far as possible
    // and rely as much as possible on abstraction
    public static IJobApplicationManager Create()
    {
        // here we have to use the low level, as there is no option to move it further
        // and the instance creation must eventually happen somewhere!
        
        // but we just pass the logger and mail sender using factory pattern also
        ILogger logger = LoggerFactory.CreateLogger();
        IMailSender mailSender = MailSenderFactory.CreateMailSender(logger);
        return new JobApplicationManager(logger, mailSender);
    }
}